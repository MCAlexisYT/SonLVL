using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;

namespace SonicRetro.SonLVL.GodotExporter
{
	public static class PointMath
	{
		#region integer points
		public static Point Add(Point a, Point b)
		{
			return new Point(
				a.X + b.X,
				a.Y + b.Y
			);
		}
		public static Point Sub(Point a, Point b)
		{
			return new Point(
				a.X - b.X,
				a.Y - b.Y
			);
		}
		public static Point Mul(Point a, Point b)
		{
			return new Point(
				a.X * b.X,
				a.Y * b.Y
			);
		}
		public static Point Div(Point a, Point b)
		{
			return new Point(
				a.X / b.X,
				a.Y / b.Y
			);
		}
		#endregion

		#region floating points
		public static PointF Add(PointF a, PointF b)
		{
			return new PointF(
				a.X + b.X,
				a.Y + b.Y
			);
		}
		public static PointF Sub(PointF a, PointF b)
		{
			return new PointF(
				a.X - b.X,
				a.Y - b.Y
			);
		}
		public static PointF Mul(PointF a, PointF b)
		{
			return new PointF(
				a.X * b.X,
				a.Y * b.Y
			);
		}
		public static PointF Div(PointF a, PointF b)
		{
			return new PointF(
				a.X / b.X,
				a.Y / b.Y
			);
		}
		#endregion
	}
}
