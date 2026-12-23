"""Synthesize short two-part cues with a soft attack and exponential release."""
import math
import struct
import wave
from pathlib import Path


def cue(name, pitches, length, level):
    samples = bytearray()
    for i in range(round(48000 * length)):
        time = i / 48000
        phase = time * len(pitches) / length
        age = (phase % 1) * length / len(pitches)
        angle = math.tau * pitches[int(phase)] * age
        tone = math.sin(angle) + .22 * math.sin(2 * angle)
        envelope = min(1, age * 220) * math.exp(-5 * (phase % 1))
        samples.extend(struct.pack("<h", round(level * tone * envelope)))
    with wave.open(str(Path(__file__).parent / "assets" / (name + ".wav")), "wb") as clip:
        clip.setparams((1, 2, 48000, 0, "NONE", ""))
        clip.writeframes(samples)


cue("Chime", [880, 1320], .24, 8200)
cue("Touch", [170], .12, 5600)
cue("Drop", [392, 294, 196], .46, 8800)
cue("Gate", [523, 659, 784], .39, 8000)
cue("Finale", [523, 659, 784, 1047, 1568], .68, 8500)
