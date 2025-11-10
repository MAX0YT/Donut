using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.ExceptionServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Donut
{
    internal class Program
    {
        
        public static double MaxMin(double value, double min, double max)
        {
            return Math.Min(Math.Max(value, min),max);
        }
        public static int MaxMin(int value, int min, int max)
        {
            return Math.Min(Math.Max(value, min), max);
        }

        static void Main(string[] args)
        {
            int width = 80;
            int height = 40;
            double aspcet = (double)width / (double)height;
            double pixelAspect = 1f / 2f;
            char[] screen = new char[width * height + 1];
            screen[width * height] = '\0';
            int count = 0;
            string gradient = " .:!/r(l1Z4H9W8$@";
            int gradientSize = gradient.Length - 1;
            Vec3 light = new Vec3(0.5,1, -1.0).Norm();
            while (true){
                Console.SetCursorPosition(0, 0);
                light = new Vec3(-0.2, 0.2, 1).Norm();
                for (int i = 0; i < width; i++){
                    for (int j = 0; j < height; j++)
                    {
                        if (i == width - 1)
                        {
                            screen[i + j * width] = '\n';
                            continue;
                        }
                        Vec2 uv = new Vec2((double)i, (double)j) / new Vec2((double)width, (double)height) * 2.0f - 1.0f;
                        uv.x *= aspcet * pixelAspect;
                        Vec3 ro = new Vec3(-3.1,0,0);
                        Vec3 rd = new Vec3(1, uv).Norm();
                        ro = Vec3.rotateY(ro, count * 0.017);
                        rd = Vec3.rotateY(rd, count * 0.017);
                        ro = Vec3.rotateZ(ro, count * 0.015);
                        rd = Vec3.rotateZ(rd, count * 0.015);
                        ro = Vec3.rotateX(ro, count * 0.013);
                        rd = Vec3.rotateX(rd, count * 0.013);
                        double x = uv.x;
                        double y = uv.y;
                        char pixel = ' ';
                        int color = 0;
                        double t = Vec3.TorusIntersect(ro, rd, 1.3, 0.8);
                        ///double t = Vec3.PyramidIntersect(ro, rd, 1, 2);
                        ///double t = Vec3.Sphere(ro, rd, 1.0).x;
                        if (t > 0)
                        {
                            Vec3 hitPoint = ro + rd * t;
                            Vec3 normal = Vec3.TorusNormal(hitPoint, 1.3, 0.8);
                            ///Vec3 normal = Vec3.PyramidNormal(hitPoint, 1, 2);
                            double diff = Math.Max(0, Vec3.Scalar(hitPoint, light));
                            color = (int)(diff * gradientSize * 1.5 + 2.9);
                            color = MaxMin(color, 0, gradientSize);
                            pixel = gradient[color];
                        }
                        pixel = gradient[MaxMin(color, 0, gradientSize)];
                        screen[i + j * width] = pixel;
                    }
                }
                Console.Write(screen);
                count++;
            }
        }
    }
}
