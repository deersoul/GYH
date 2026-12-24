$ErrorActionPreference='Stop'
$voice=New-Object -ComObject SAPI.SpVoice
$ko=$voice.GetVoices('Language=412').Item(0)
$voice.Voice=$ko
$voice.Rate=-2
$lines=@('여울아, 산아. 엄마야. 문 열어.', '얘들아. 엄마 여기 있어. 이리 와.', '문 열어. 빨리. 엄마 춥단 말이야.', '여울아, 우리 꼬마 사공 손 꼭 잡아.', '밖에서 누가 불러도 문을 열면 안 돼.')
for($j=0;$j -lt $lines.Count;$j++){
    $stream=New-Object -ComObject SAPI.SpFileStream
    $stream.Open((Join-Path (Get-Location) "tmp/echo-line$j.wav"),3,$false)
    $voice.AudioOutputStream=$stream
    [void]$voice.Speak($lines[$j],0)
    $stream.Close()
}
