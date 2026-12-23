"""Build the course kit. Dimensions are in metres, Y is up."""
from math import sin, cos, pi, tau
from pathlib import Path

assets = Path(__file__).parent / "assets"


class Mesh:
    def __init__(self, name):
        self.name = name
        self.lines = ["o " + name]
        self.count = 0

    def point(self, position, normal):
        for prefix, values in (("v", position), ("vn", normal)):
            self.lines.append(prefix + " " + " ".join(f"{v:.6f}" for v in values))
        self.count += 1
        return self.count

    def surface(self, rows):
        for bottom, top in zip(rows, rows[1:]):
            for i in range(len(top)):
                face = bottom[i-1], top[i-1], top[i], bottom[i]
                self.lines.append("f " + " ".join(f"{k}//{k}" for k in face))

    def sphere(self, center, size, steps, angles=(-pi/2, pi/2)):
        rows = []
        for j in range(steps + 1):
            latitude = angles[0] + (angles[1] - angles[0]) * j / steps
            row = []
            for i in range(steps * 2):
                a = pi * i / steps
                n = cos(a)*cos(latitude), sin(latitude), sin(a)*cos(latitude)
                row.append(self.point([c + r*v for c,r,v in zip(center,size,n)],
                                      [v/r for r,v in zip(size,n)]))
            rows.append(row)
        self.surface(rows)

    def save(self):
        (assets / (self.name + ".obj")).write_text("\n".join(self.lines) + "\n")


def rounded(name, x, y, z, radius, bevel):
    mesh = Mesh(name)
    rows = []
    for side in (-1, 1):
        for step in range(4):
            angle = (step - 3 if side < 0 else step) * pi / 6
            row = []
            for corner, (sx, sz) in enumerate(((1,1), (-1,1), (-1,-1), (1,-1))):
                for i in range(7):
                    a = (corner + i / 6) * pi / 2
                    r = radius - bevel * (1 - cos(angle))
                    row.append(mesh.point((sx*(x/2-radius) + r*cos(a),
                                           side*(y/2-bevel) + bevel*sin(angle),
                                           sz*(z/2-radius) + r*sin(a)),
                                          (cos(a)*cos(angle), sin(angle), sin(a)*cos(angle))))
            if not rows:
                rows.append([mesh.point((0,-y/2,0), (0,-1,0))] * len(row))
            rows.append(row)
    rows.append([mesh.point((0,y/2,0), (0,1,0))] * len(row))
    mesh.surface(rows)
    mesh.save()


rounded("Pontoon", 9, 1.1, 29.97, .85, .11)
rounded("Bumper", 2.2, 1.3, 1.5, .38, .19)
ball = Mesh("Marble")
ball.sphere((0,0,0), (.55,)*3, 32)
ball.save()
bands = Mesh("Bands")
for a, b in ((-.39,-.31), (-.19,.19), (.31,.39)):
    bands.sphere((0,0,0), (.554,)*3, 32, (a,b))
bands.save()
cloud = Mesh("Cloud")
for x,y,z,r in ((0,0,0,5),(-5,-1,1,3.7),(5,-1,1,3.2),(2,-1,-4,4),(-2,-2,3,4)):
    cloud.sphere((x,y,z), (r,r*.78,r), 9)
cloud.save()
