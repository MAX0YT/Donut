using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace Donut
{
    internal struct Vec2
    {
        public double x;
        public double y;

        public Vec2(double x, double y)
        {
            this.x = x;
            this.y = y;
        }
        public static Vec2 operator +(Vec2 a, double scalar)
        {
            return new Vec2(a.x + scalar, a.y + scalar);
        }
        public static Vec2 operator +(Vec2 a, Vec2 b)
        {
            return new Vec2(a.x + b.x, a.y + b.y);
        }
        public static Vec2 operator -(Vec2 a, double scalar)
        {
            return new Vec2(a.x - scalar, a.y - scalar);
        }
        public static Vec2 operator -(Vec2 a, Vec2 b)
        {
            return new Vec2 (a.x - b.x, a.y - b.y);
        }
        public static Vec2 operator *(Vec2 a, double scalar)
        {
            return new Vec2(a.x * scalar, a.y * scalar);
        }
        public static Vec2 operator *(Vec2 a, Vec2 b)
        {
            return new Vec2(a.x * b.x, a.y * b.y);
        }
        public static Vec2 operator /(Vec2 a, double scalar)
        {
            return new Vec2(a.x / scalar, a.y / scalar);
        }
        public static Vec2 operator /(Vec2 a, Vec2 b)
        {
            return new Vec2(a.x / b.x, a.y/ b.y);
        }
        public double Length()
        {
            return (double)Math.Sqrt(x * x + y * y);
        }
    }

    internal struct Vec3
    {
        public double x;
        public double y;
        public double z;

        public Vec3(double x, double y, double z)
        {
            this.x = x;
            this.y = y;
            this.z = z;
        }
        public Vec3(double x, Vec2 vec2)
        {
            this.x = x;
            this.y = vec2.x;
            this.z = vec2.y;
        }
        public static Vec3 operator +(Vec3 a, double scalar)
        {
            return new Vec3(a.x + scalar, a.y + scalar, a.z + scalar);
        }
        public static Vec3 operator +(Vec3 a, Vec3 b)
        {
            return new Vec3(a.x + b.x, a.y + b.y, a.z + b.z);
        }
        public static Vec3 operator -(Vec3 a, double scalar)
        {
            return new Vec3(a.x - scalar, a.y - scalar, a.z - scalar);
        }
        public static Vec3 operator -(Vec3 a, Vec3 b)
        {
            return new Vec3(a.x - b.x, a.y - b.y, a.z - b.z);
        }
        public static Vec3 operator *(Vec3 a, double scalar)
        {
            return new Vec3(a.x * scalar, a.y * scalar, a.z * scalar);
        }
        public static Vec3 operator *(Vec3 a, Vec3 b)
        {
            return new Vec3(a.x * b.x, a.y * b.y, a.z * b.z);
        }
        public static Vec3 operator /(Vec3 a, double scalar)
        {
            return new Vec3(a.x / scalar, a.y / scalar, a.z / scalar);
        }
        public static Vec3 operator /(Vec3 a, Vec3 b)
        {
            return new Vec3(a.x / b.x, a.y / b.y, a.z / b.z);
        }
        public double Length()
        {
            return (double)Math.Sqrt(x * x + y * y + z * z);
        }
        public Vec3 Norm()
        {
            return new Vec3(x, y, z) / this.Length();
        }
        static public double Scalar(Vec3 a, Vec3 b)
        {
            return a.x * b.x + a.y * b.y + a.z * b.z;
        }
        static public Vec3 rotateX(Vec3 a, double angle)
        {
            Vec3 b = a;
            b.z = a.z * Math.Cos(angle) - a.y * Math.Sin(angle);
            b.y = a.z * Math.Sin(angle) + a.y * Math.Cos(angle);
            return b;
        }

        static public Vec3 rotateY(Vec3 a, double angle)
        {
            Vec3 b = a;
            b.x = a.x * Math.Cos(angle) - a.z * Math.Sin(angle);
            b.z = a.x * Math.Sin(angle) + a.z * Math.Cos(angle);
            return b;
        }

        static public Vec3 rotateZ(Vec3 a, double angle)
        {
            Vec3 b = a;
            b.x = a.x * Math.Cos(angle) - a.y * Math.Sin(angle);
            b.y = a.x * Math.Sin(angle) + a.y * Math.Cos(angle);
            return b;
        }
        static public Vec2 Sphere(Vec3 ro, Vec3 rd, double r)
        {
            double b = Scalar(ro, rd);
            double c = Scalar(ro, ro) - r * r;
            double h = b * b - c;
            if (h < 0) return new Vec2(-1f, -1f);
            h = Math.Sqrt(h);
            return new Vec2(-b + h, -b - h);
        }
        static public double TorusIntersect(Vec3 ro, Vec3 rd, double R, double r)
        {
            double po = 1.0;

            double Ra2 = R * R;
            double ra2 = r * r;

            double m = Scalar(ro, ro);
            double n = Scalar(ro, rd);

            double k = (m - ra2 - Ra2) / 2.0;
            double k3 = n;
            double k2 = n * n + Ra2 * rd.z * rd.z + k;
            double k1 = k * n + Ra2 * ro.z * rd.z;
            double k0 = k * k + Ra2 * ro.z * ro.z - Ra2 * ra2;

            if (Math.Abs(k3 * (k3 * k3 - k2) + k1) < 0.01)
            {
                po = -1.0;
                double tmp = k1; k1 = k3; k3 = tmp;
                k0 = 1.0 / k0;
                k1 = k1 * k0;
                k2 = k2 * k0;
                k3 = k3 * k0;
            }

            double c2 = 2.0 * k2 - 3.0 * k3 * k3;
            double c1 = k3 * (k3 * k3 - k2) + k1;
            double c0 = k3 * (k3 * (-3.0 * k3 * k3 + 4.0 * k2) - 8.0 * k1) + 4.0 * k0;

            c2 /= 3.0;
            c1 *= 2.0;
            c0 /= 3.0;

            double Q = c2 * c2 + c0;
            double R_val = 3.0 * c0 * c2 - c2 * c2 * c2 - c1 * c1;  // Renamed R to R_val to avoid conflict

            double h = R_val * R_val - Q * Q * Q;
            double z = 0.0;
            if (h < 0.0)
            {
                // 4 intersections
                double sQ = Math.Sqrt(Q);
                double arg = R_val / (sQ * Q);
                if (arg < -1.0) arg = -1.0;
                if (arg > 1.0) arg = 1.0;
                z = 2.0 * sQ * Math.Cos(Math.Acos(arg) / 3.0);
            }
            else
            {
                // 2 intersections
                double sQ = Math.Pow(Math.Sqrt(h) + Math.Abs(R_val), 1.0 / 3.0);
                z = Math.Sign(R_val) * Math.Abs(sQ + Q / sQ);
            }
            z = c2 - z;

            double d1 = z - 3.0 * c2;
            double d2 = z * z - 3.0 * c0;
            if (Math.Abs(d1) < 1.0e-4)
            {
                if (d2 < 0.0) return -1.0;
                d2 = Math.Sqrt(d2);
            }
            else
            {
                if (d1 < 0.0) return -1.0;
                d1 = Math.Sqrt(d1 / 2.0);
                d2 = c1 / d1;
            }

            //----------------------------------

            double result = 1e20;

            h = d1 * d1 - z + d2;
            if (h > 0.0)
            {
                h = Math.Sqrt(h);
                double t1 = -d1 - h - k3; t1 = (po < 0.0) ? 2.0 / t1 : t1;
                double t2 = -d1 + h - k3; t2 = (po < 0.0) ? 2.0 / t2 : t2;
                if (t1 > 0.0) result = Math.Min(result, t1);
                if (t2 > 0.0) result = Math.Min(result, t2);
            }

            h = d1 * d1 - z - d2;
            if (h > 0.0)
            {
                h = Math.Sqrt(h);
                double t1 = d1 - h - k3; t1 = (po < 0.0) ? 2.0 / t1 : t1;
                double t2 = d1 + h - k3; t2 = (po < 0.0) ? 2.0 / t2 : t2;
                if (t1 > 0.0) result = Math.Min(result, t1);
                if (t2 > 0.0) result = Math.Min(result, t2);
            }

            return (result < 1e20) ? result : -1.0;
        }
        public static Vec3 TorusNormal(Vec3 p, double R, double r)
        {
            // Для тора с центром в (0,0,0) и осью Z
            double d = Math.Sqrt(p.x * p.x + p.y * p.y);
            if (d < 0.001) return new Vec3(0, 0, 1); // избегаем деления на ноль

            // Нормаль тора вычисляется через градиент функции тора
            double factor = 1.0 - R / d;
            return new Vec3(p.x * factor, p.y * factor, p.z).Norm();
        }
        static public Vec3 Cross(Vec3 a, Vec3 b)
        {
            return new Vec3(
                a.y * b.z - a.z * b.y,
                a.z * b.x - a.x * b.z,
                a.x * b.y - a.y * b.x
            );
        }

        static public double PlaneIntersect(Vec3 ro, Vec3 rd, Vec3 p0, Vec3 n)
        {
            double denom = Scalar(n, rd);
            if (Math.Abs(denom) > 1e-6)
            {
                return Scalar(p0 - ro, n) / denom;
            }
            return -1;
        }

        static public bool PointInTriangle(Vec3 p, Vec3 a, Vec3 b, Vec3 c)
        {
            Vec3 v0 = b - a;
            Vec3 v1 = c - a;
            Vec3 v2 = p - a;
            double dot00 = Scalar(v0, v0);
            double dot01 = Scalar(v0, v1);
            double dot02 = Scalar(v0, v2);
            double dot11 = Scalar(v1, v1);
            double dot12 = Scalar(v1, v2);
            double denom = dot00 * dot11 - dot01 * dot01;
            if (Math.Abs(denom) < 1e-6) return false;
            double invDenom = 1 / denom;
            double u = (dot11 * dot02 - dot01 * dot12) * invDenom;
            double v = (dot00 * dot12 - dot01 * dot02) * invDenom;
            return (u >= 0) && (v >= 0) && (u + v <= 1);
        }

        static public double PyramidIntersect(Vec3 ro, Vec3 rd, double s, double h)
        {
            double minT = 1e20;
            Vec3 apex = new Vec3(0, 0, h);

            // Base
            Vec3 baseP0 = new Vec3(0, 0, 0);
            Vec3 baseN = new Vec3(0, 0, -1);
            double t = PlaneIntersect(ro, rd, baseP0, baseN);
            if (t > 0)
            {
                Vec3 hit = ro + rd * t;
                if (Math.Abs(hit.x) <= s && Math.Abs(hit.y) <= s)
                {
                    minT = Math.Min(minT, t);
                }
            }

            // Side 1 (+x)
            Vec3 b1 = new Vec3(s, s, 0);
            Vec3 b2 = new Vec3(s, -s, 0);
            Vec3 side1N = Cross(b2 - apex, b1 - apex); // Order for outward
            t = PlaneIntersect(ro, rd, apex, side1N);
            if (t > 0)
            {
                Vec3 hit = ro + rd * t;
                if (PointInTriangle(hit, apex, b1, b2))
                {
                    minT = Math.Min(minT, t);
                }
            }

            // Side 2 (-x)
            Vec3 b3 = new Vec3(-s, s, 0);
            Vec3 b4 = new Vec3(-s, -s, 0);
            Vec3 side2N = Cross(b3 - apex, b4 - apex); // Order for outward
            t = PlaneIntersect(ro, rd, apex, side2N);
            if (t > 0)
            {
                Vec3 hit = ro + rd * t;
                if (PointInTriangle(hit, apex, b3, b4))
                {
                    minT = Math.Min(minT, t);
                }
            }

            // Side 3 (+y)
            Vec3 side3N = Cross(b1 - apex, b3 - apex);
            t = PlaneIntersect(ro, rd, apex, side3N);
            if (t > 0)
            {
                Vec3 hit = ro + rd * t;
                if (PointInTriangle(hit, apex, b1, b3))
                {
                    minT = Math.Min(minT, t);
                }
            }

            // Side 4 (-y)
            Vec3 side4N = Cross(b2 - apex, b4 - apex);
            t = PlaneIntersect(ro, rd, apex, side4N);
            if (t > 0)
            {
                Vec3 hit = ro + rd * t;
                if (PointInTriangle(hit, apex, b2, b4))
                {
                    minT = Math.Min(minT, t);
                }
            }

            return (minT < 1e20) ? minT : -1.0;
        }

        public static Vec3 PyramidNormal(Vec3 p, double s, double h)
        {
            double eps = 1e-4;
            Vec3 apex = new Vec3(0, 0, h);
            Vec3 center = new Vec3(0, 0, h * 0.5);

            // Base
            Vec3 baseN = new Vec3(0, 0, -1);
            Vec3 baseP0 = new Vec3(0, 0, 0);
            if (Math.Abs(Scalar(p - baseP0, baseN)) < eps && Math.Abs(p.x) <= s + eps && Math.Abs(p.y) <= s + eps)
            {
                Vec3 n = baseN.Norm();
                if (Scalar(n, p - center) < 0) n = n * -1;
                return n;
            }

            // Side 1 (+x)
            Vec3 b1 = new Vec3(s, s, 0);
            Vec3 b2 = new Vec3(s, -s, 0);
            Vec3 v1 = b1 - apex;
            Vec3 v2 = b2 - apex;
            Vec3 side1N = Cross(v2, v1);
            if (Math.Abs(Scalar(p - apex, side1N)) < eps && PointInTriangle(p, apex, b1, b2))
            {
                Vec3 n = side1N.Norm();
                if (Scalar(n, p - center) < 0) n = n * -1;
                return n;
            }

            // Side 2 (-x)
            Vec3 b3 = new Vec3(-s, s, 0);
            Vec3 b4 = new Vec3(-s, -s, 0);
            v1 = b3 - apex;
            v2 = b4 - apex;
            Vec3 side2N = Cross(v1, v2);
            if (Math.Abs(Scalar(p - apex, side2N)) < eps && PointInTriangle(p, apex, b3, b4))
            {
                Vec3 n = side2N.Norm();
                if (Scalar(n, p - center) < 0) n = n * -1;
                return n;
            }

            // Side 3 (+y)
            v1 = b1 - apex;
            v2 = b3 - apex;
            Vec3 side3N = Cross(v1, v2);
            if (Math.Abs(Scalar(p - apex, side3N)) < eps && PointInTriangle(p, apex, b1, b3))
            {
                Vec3 n = side3N.Norm();
                if (Scalar(n, p - center) < 0) n = n * -1;
                return n;
            }

            // Side 4 (-y)
            v1 = b2 - apex;
            v2 = b4 - apex;
            Vec3 side4N = Cross(v1, v2);
            if (Math.Abs(Scalar(p - apex, side4N)) < eps && PointInTriangle(p, apex, b2, b4))
            {
                Vec3 n = side4N.Norm();
                if (Scalar(n, p - center) < 0) n = n * -1;
                return n;
            }

            return new Vec3(0, 0, 0);
        }
    }
}
