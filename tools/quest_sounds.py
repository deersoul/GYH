"""Render the original quest cues with the Python standard library."""
import math
import random
import wave
from pathlib import Path
from struct import pack

OUT = Path(__file__).resolve().parents[1] / "Assets/Resources/Combat"
RATE = 44100


def render(name, length, notes, peak):
    rng = random.Random(721)
    samples = [0.0] * round(length * RATE)
    # A string pluck followed by the slightly detuned partials of a small bronze bell.
    for start, pitch, volume, decay in notes:
        offset = round(start * RATE)
        for i in range(len(samples) - offset):
            t = i / RATE
            p = math.tau * pitch * t
            body = math.exp(-t / decay)
            tone = (math.sin(p) + 0.15 * math.sin(p * 1.004)) * body
            tone += (0.33 * math.sin(p * 2.015) + 0.15 * math.sin(p * 3.017)
                     + 0.095 * math.sin(p * 4.72)) * body**2
            click = math.exp(-t * 92) * (0.26 * math.sin(p * 0.51) + 0.063 * rng.uniform(-1, 1))
            samples[i + offset] += volume * (tone + click) * (1 - math.exp(-t * 590))
    for delay, amount in [(0.032, 0.091), (0.068, 0.066), (0.103, 0.038)]:
        n = round(delay * RATE)
        for i in range(n, len(samples)):
            samples[i] += amount * samples[i - n]
    gain = peak / max(map(abs, samples))
    pcm = [round(32767 * s * gain * min(1, i / (RATE * .084)))
           for i, s in enumerate(reversed(samples))]
    with wave.open(str(OUT / (name + ".wav")), "wb") as f:
        f.setparams((1, 2, RATE, 0, "NONE", ""))
        f.writeframes(pack("<%dh" % len(pcm), *reversed(pcm)))


if __name__ == "__main__":
    OUT.mkdir(parents=True, exist_ok=True)
    render("TempleBell", 3.8, [(0, 146.83, .84, 1.61), (.002, 147.62, .54, 1.36),
                              (0, 313.5, .37, 1.12), (.007, 417.1, .24, .97),
                              (0, 693.4, .29, .49), (0, 94.1, .65, .09)], .77)
    render("QuestAccept", .64, [(0, 440, .94, .102), (.104, 659.25, .8, .145)], .54)
    render("QuestComplete", 1.38, [(0, 293.66, .85, .28), (.037, 440, .68, .18),
                                  (.127, 587.33, .76, .21), (.235, 880, .59, .22),
                                  (.394, 1174.66, .46, .243), (.398, 587.33, .47, .32)], .59)
