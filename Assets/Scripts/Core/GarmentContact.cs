using System;

namespace GYH
{
    public sealed partial class Guide
    {
        // The skirt is a closed sheet around a moving waist-to-hem axis. Keep
        // samples ordered along each meridian so neighbouring folds cannot invert.
        const int Sectors=120, Rows=13, OuterRows=8, PanelWidth=34;
        readonly Drape[] outer={new Drape(10,6,false,false,.092f),new Drape(10,6,false,false,.092f)};
        readonly V[] directions=MakeDirections();
        readonly V[] inner=new V[(Rows+1)*Pitch];
        readonly float[] radius=new float[(Rows+1)*Pitch], outerRadius=new float[(OuterRows+1)*Pitch];
        readonly float[] outerHeight=new float[(OuterRows+1)*Pitch];
        readonly V[][] tails={new V[46],new V[46],new V[46],new V[46],new V[46],new V[46]};
        V waistCenter,slope;
        static V[] MakeDirections()
        {
            var d=new V[Sectors+1];
            for(int i=0;i<Sectors;i++)d[i]=Ring(i*2*Pi/Sectors);
            d[Sectors]=d[0];
            return d;
        }
        V Axis(float y)
        {
            V v=waistCenter+slope*(waistCenter.y-y);
            v.y=y;return v;
        }
        void SetInnerSurface(Motion a)
        {
            waistCenter=a.waist;
            V average=new V();
            for(int j=0;j<Sectors;j+=5) average+=grid[j];
            average*=5f/Sectors;
            slope=(average-waistCenter)*(1/Math.Max(.36f,waistCenter.y-average.y));
            slope.y=0;
            V rear=a.hip-Axis(a.hip.y);
            for(int j=0;j<Sectors;j++)
            {
                V ray=directions[j];
                float seat=V.Dot(rear,ray)+.088f*Math.Abs(ray.x)+.129f;
                for(int k=Rows;k>=0;k--)
                {
                    int i=k*Pitch+j;
                    V p=grid[i];
                    if(k<Rows) p.y=Movement.Clamp(p.y,.061f+k*.012f,inner[i+Pitch].y-.012f);
                    V axis=Axis(p.y);
                    float r=Math.Max(.115f,V.Dot(p-axis,ray));
                    // During a tuck the skirt axis swings forward. Bridge the
                    // gap behind the pelvis even when two rows straddle it.
                    r=Math.Max(r,seat-.57f*Math.Abs(p.y-a.hip.y));
                    // Project outward along the pleat, including the far side
                    // of a knee when an abrupt step crosses a whole fabric cell.
                    for(int b=0;b<legs.Length;b++)
                    {
                        Capsule bone=legs[b];
                        float padding=bone.r+.033f;
                        V v=bone.a-axis;
                        V normal=new V(ray.z,0,-ray.x);
                        float side=V.Dot(v,normal),d=V.Dot(bone.line,normal);
                        float across=d*d+bone.line.y*bone.line.y;
                        float along=V.Dot(bone.line,ray);
                        float t=-(side*d+v.y*bone.line.y)/Math.Max(.000001f,across);
                        // Find the far exit of the entire capsule. The closest
                        // point to the ray misses the thigh when it lies almost
                        // horizontally inside the skirt during a roll.
                        if(across<.000001f)t=along>0?1:0;
                        else
                        {
                            float h=padding*padding-Square(side+t*d)-Square(v.y+t*bone.line.y);
                            if(h<=0)continue;
                            t=Sat(t+along*(float)Math.Sqrt(h/(across*(across+along*along))));
                        }
                        float gap=padding*padding-Square(side+t*d)-Square(v.y+t*bone.line.y);
                        if(gap>0)r=Math.Max(r,V.Dot(v+bone.line*t,ray)+(float)Math.Sqrt(gap));
                    }
                    // Gather the first pleats at the waistband. Without this
                    // constraint the first free row can jump across the knot.
                    radius[i]=r=Math.Min(r,.17f+1.65f*(waistCenter.y-p.y));
                    inner[i]=grid[i]=axis+ray*r;
                }
            }
            // Distribute the knee contact over nearby pleats. A single isolated
            // peak would otherwise form a spike through the next strip of silk.
            for(int pass=0;pass<2;pass++)
            for(int j=0;j<Sectors;j++)
            for(int t=0;t<Rows;t++)
            {
                int k=pass==0?t:Rows-1-t;
                int i=k*Pitch+j;
                int n=pass==0?i-Pitch:i+Pitch;
                float r=radius[i];
                if(n>=0)r=Math.Max(r,radius[n]-1.12f*Math.Abs(inner[n].y-inner[i].y));
                int l=k*Pitch+(j+Sectors-1)%Sectors,b=k*Pitch+(j+1)%Sectors;
                r=Math.Max(r,Math.Max(radius[l],radius[b])-.032f);
                radius[i]=r=Math.Min(r,.17f+1.65f*(waistCenter.y-inner[i].y));
                inner[i]=grid[i]=Axis(inner[i].y)+directions[j]*r;
            }
            for(int k=0;k<=Rows;k++)
            {
                int i=k*Pitch;
                inner[i+Sectors]=grid[i+Sectors]=grid[i];
                radius[i+Sectors]=radius[i];
            }
            Array.Clear(outerRadius,0,outerRadius.Length);
        }

        // Sample the deformed lining at the contact height. The outer panels
        // have independent inertia, so a fixed material offset isn't sufficient.
        float Section(int j,float y,bool includeOuter)
        {
            int i=Rows*Pitch+j;
            while(i>=Pitch && inner[i-Pitch].y>y)i-=Pitch;
            float r=radius[i];
            if(i>=Pitch)
                r+=(radius[i-Pitch]-r)*Sat((inner[i].y-y)/(inner[i].y-inner[i-Pitch].y));
            if(!includeOuter) return r;
            i=OuterRows*Pitch+j;
            if(outerRadius[i]<=0 || y<outerHeight[j]-.033f)return r;
            while(i>=Pitch && outerHeight[i-Pitch]>y)i-=Pitch;
            float over=outerRadius[i];
            if(i>=Pitch)over+=(outerRadius[i-Pitch]-over)*Sat((outerHeight[i]-y)/(outerHeight[i]-outerHeight[i-Pitch]));
            return Math.Max(r,over);
        }
        void ProjectCloth(ref V p,float gap,bool includeOuter)
        {
            if(p.y>waistCenter.y+.088f)return;
            V axis=Axis(p.y),ray=p-axis;
            float dist=ray.Length;
            if(dist>.93f)return;
            ray=dist>.0001f?ray*(1/dist):North;
            float u=(float)Math.Atan2(ray.x,ray.z)*(Sectors/(2*Pi));
            if(u<0)u+=Sectors;
            int col=Math.Min((int)u,Sectors-1);
            float left=Section(col,p.y,includeOuter), right=Section(col+1,p.y,includeOuter);
            float boundary=left+(right-left)*(u-col);
            if(includeOuter)
            {
                // A sleeve or sash spans several narrow folds. Include the
                // ridges on both sides of the projected point.
                boundary=Math.Max(boundary,Math.Max(Section((col+Sectors-2)%Sectors,p.y,true),
                    Section((col+3)%Sectors,p.y,true)));
            }
            float fade=1-Ease((p.y-waistCenter.y)/.088f);
            if(dist<boundary+gap)p+=ray*((boundary+gap-dist)*fade);
        }
        readonly V[] ringMoves=new V[25];
        void SleeveContact(Drape silk,V start,V wrist)
        {
            V spine=(wrist-start).Unit;
            for(int k=0;k<=24;k++)
            {
                float u=k/24f;
                int row=k*Pitch;
                V center=(grid[row]+grid[row+12])*.5f;
                V shift=new V();
                for(int j=0;j<8;j++)shift+=silk.Offset(j/8f,u);
                shift*=.125f;
                shift-=spine*V.Dot(shift,spine);
                center+=shift;
                for(int j=0;j<24;j++)
                {
                    V dir=sleeveRays[j];
                    float r=V.Dot(grid[row+j]+silk.Offset(j/24f,u)-center,dir);
                    grid[row+j]=center+dir*Math.Max(.045f,r);
                }
            }
            // Translate a whole cross section away from the skirt. Moving
            // individual vertices through the arm would turn the cuff inside out.
            for(int k=0;k<=24;k++)
            {
                int row=k*Pitch;
                V move=new V();
                for(int pass=0;pass<2;pass++)
                {
                    ClearDetails(row,spine,ref move);
                    for(int j=0;j<24;j++)
                    {
                        V p=grid[row+(pass==0?j:23-j)]+move;
                        if(p.y>waistCenter.y+.065f)continue;
                        V hit=p;
                        ProjectCloth(ref hit,.044f,true);
                        V correction=hit-p;
                        float dx=V.Dot(correction,correction);
                        if(dx>.0000001f)
                        {
                            // Follow the flared skirt up towards the waist when the
                            // horizontal contact normal is parallel to the forearm.
                            V normal=correction+Up*(.62f*(float)Math.Sqrt(dx));
                            V projected=normal-spine*V.Dot(normal,spine);
                            move+=projected*Math.Min(2.7f,dx/Math.Max(.00000001f,V.Dot(projected,projected)));
                        }
                    }
                }
                ringMoves[k]=move;
            }
            // Spread a contact over adjacent sections to avoid a sharp ridge.
            for(int k=0;k<=24;k++)
            {
                int row=k*Pitch;
                V move=ringMoves[k];
                for(int n=Math.Max(0,k-4);n<=Math.Min(24,k+4);n++)
                {
                    V support=ringMoves[n]*(1-Ease(Math.Abs(k-n)*.22f));
                    if(V.Dot(support,support)>V.Dot(move,move))move=support;
                }
                ClearDetails(row,spine,ref move);
                // Compress the loose side of the silk into the empty space
                // inside a sleeve before lifting the entire upper contour.
                float lift=move.Length;
                V axisOfPush=move.Unit;
                float low=0,high=0;
                for(int j=1;j<24;j++)
                {
                    float d=V.Dot(grid[row+j]-grid[row],axisOfPush);
                    low=Math.Min(low,d);
                    high=Math.Max(high,d);
                }
                float span=high-low;
                float compression=span<.12f?0:Math.Min(.46f,Math.Min((span-.12f)/span,lift*.82f/span));
                V origin=grid[row];
                for(int j=0;j<24;j++)
                {
                    float depth=V.Dot(grid[row+j]-origin,axisOfPush)-low;
                    grid[row+j]+=move-axisOfPush*(depth*compression);
                }
                grid[row+24]=grid[row];
            }
        }
        // Project along the depth axis. Keeping the other coordinates preserves
        // the ordering of the two tails on each knot.
        float CoverDepth(float x,float y,int sign)
        {
            V axis=Axis(y);
            if(y>waistCenter.y+.042f)return waistCenter.z+sign*.16f;
            float dx=x-axis.x,r=.18f;
            for(int step=0;step<3;step++)
            {
                V p=new V(x,y,axis.z+sign*r);
                ProjectCloth(ref p,.027f,true);
                V offset=p-axis;
                r=Math.Max(r,(float)Math.Sqrt(Math.Max(0,V.Dot(offset,offset)-dx*dx)));
            }
            return axis.z+sign*r;
        }
        void SeparateTail(int id,V root,float width,V path)
        {
            bool hair=id>=4;
            int sign=id%2==0?1:-1;
            int side=id<2?-1:1;
            V last=root;
            for(int j=0;j<=22;j++)
            {
                int i=Pitch*j;
                float f=j/22f,free=Ease(f*8);
                V p=(grid[i]+grid[i+1])*.5f;
                V edge=grid[i+1]-grid[i];
                float seam=Ease(j/4f);
                if(hair)
                {
                    edge.z=0;
                    edge=Lerp(Right,edge.Unit,seam).Unit*(width*(.28f+.72f*seam));
                    p.y+=(id==4?1:-1)*(.008f*(1-seam));
                    if(j>0)
                    {
                        p.z=Math.Min(p.z,last.z-.003f);
                        for(int pass=0;pass<(id==5?2:1);pass++)
                        {
                            // The lower tie can descend into a sash after
                            // separating from the upper tie. Check it again.
                            for(int b=1;b<=3;b+=2)
                            for(int l=0;l<=22;l++)
                            {
                                V q=(tails[b][2*l]+tails[b][2*l+1])*.5f;
                                if(Math.Abs(q.y-p.y)<.071f && Math.Abs(q.x-p.x)<.082f)
                                    p.z=Math.Min(p.z,q.z-.059f);
                            }
                            if(p.y<waistCenter.y+.03f)p.z=Math.Min(p.z,CoverDepth(p.x,p.y,-1));
                            if(id!=5)break;
                            for(int b=1;b<=22;b++)
                            {
                                V q=(tails[4][b*2]+tails[4][b*2+1])*.5f;
                                if(Math.Abs(q.z-p.z)<.023f && Math.Abs(q.x-p.x)<.074f)
                                    p.y=Math.Min(p.y,q.y-.056f*free);
                            }
                        }
                    }
                }
                else
                {
                    edge.y=0;
                    edge=Lerp(Right,edge.Unit,seam).Unit*(width*(.25f+.75f*seam));
                    p.x=root.x+side*Math.Max(edge.Length+.001f,side*(p.x-root.x));
                    float target=root.y+path.y*f;
                    p.y=target+Movement.Clamp(p.y-target,-.059f,.059f)*free;
                    if(j>0)
                    {
                        p.y=Math.Min(last.y-.003f,p.y);
                        p.x=root.x+side*Math.Max((width+.007f)*free,side*(p.x-root.x));
                        float depth=sign*p.z;
                        for(int b=-1;b<=1;b++)
                            depth=Math.Max(depth,KnotDepth(p.x+b*edge.x,p.y,sign)-sign*b*edge.z+.01f);
                        p.z=depth*sign;
                    }
                }
                last=p;
                grid[i]=tails[id][j*2]=p-edge;
                grid[i+1]=tails[id][j*2+1]=p+edge;
            }
        }
        void OuterPanel(Motion a,int side)
        {
            // Aligned angular seams prevent the coarser overdress triangles
            // cutting through peaks of the embroidered inner pleats.
            for(int j=0;j<=PanelWidth;j++)
            {
                int col=side<0?Sectors/2-PanelWidth-1+j:Sectors/2+1+j;
                float u=j/(float)PanelWidth;
                for(int k=0;k<=OuterRows;k++)
                {
                    float h=1-k/(float)OuterRows;
                    float y=inner[(Rows-OuterRows+k)*Pitch+col].y;
                    grid[k*Pitch+j]=Axis(y)+directions[col]*(Section(col,y,false)+.023f+.008f*h*Sin(u*11));
                }
            }
            Drape sheet=outer[(side+1)/2];
            sheet.Step(this,PanelWidth,OuterRows,true,a,null,1);
            for(int j=0;j<=PanelWidth;j++)
            {
                int col=side<0?Sectors/2-PanelWidth-1+j:Sectors/2+1+j;
                V ray=directions[col];
                for(int k=OuterRows;k>=0;k--)
                {
                    int i=k*Pitch+j,index=k*Pitch+col;
                    float h=1-k/(float)OuterRows;
                    V p=grid[i],shift=sheet.Offset(j/(float)PanelWidth,h);
                    float support=Section(col,p.y,false);
                    float r=Math.Max(support+.021f,V.Dot(p-Axis(p.y)+shift,ray)+.18f*Math.Abs(shift.y));
                    r=Math.Min(r,.205f+1.85f*(waistCenter.y-p.y));
                    outerHeight[index]=p.y;
                    outerRadius[index]=r;
                    grid[i]=Axis(p.y)+ray*r;
                }
            }
            SurfaceGrid(PanelWidth,OuterRows,0x154456,Fabric.Jade,1,false);
        }
    }
}

