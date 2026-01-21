using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace YoloOnnx
{
    public class Boxes
    {
        /// <summary>
        /// 置信度
        /// </summary>
        public float Confidence { get; set; }

        /// <summary>
        /// 原图边界框X中心坐标
        /// </summary>
        public float X { get; set; }

        /// <summary>
        /// 原图边界框Y中心坐标
        /// </summary>
        public float Y { get; set; }

        /// <summary>
        /// 原图边界框宽
        /// </summary>
        public float Width { get; set; }

        /// <summary>
        /// 原图边界框高
        /// </summary>
        public float Height { get; set; }

        /// <summary>
        /// 原图边界框角度(弧度)
        /// </summary>
        public float Angle { get; set; }

        /// <summary>
        /// 分类索引ID
        /// </summary>
        public int LabelId { get; set; }

        public int BoxIndex { get; set; }

        /// <summary>
        /// 所属分类名称
        /// </summary>
        public string LabelName { get; set; }

        /// <summary>
        /// 分割掩码
        /// </summary>
        public byte[,] Mask { get; set; }

        /// <summary>
        /// 姿态检测关键点信息
        /// </summary>
        public KeyPoint[] KeyPoints { get; set; }

        /// <summary>
        /// 将角点格式 (x1,y1,x2,y2) 转换为中心点格式 (cx,cy,w,h) 并返回元组
        /// </summary>
        public static (float cx, float cy, float w, float h) XYXYToXYWH(float x1, float y1, float x2, float y2)
        {
            float w = x2 - x1;
            float h = y2 - y1;
            float cx = x1 + w / 2f;
            float cy = y1 + h / 2f;
            return (cx, cy, w, h);
        }

        /// <summary>
        /// 使用角点格式 (x1,y1,x2,y2) 设置当前 Boxes（就地修改 X,Y,Width,Height）
        /// </summary>
        public void SetFromXYXY(float x1, float y1, float x2, float y2)
        {
            var t = XYXYToXYWH(x1, y1, x2, y2);
            X = t.cx;
            Y = t.cy;
            Width = t.w;
            Height = t.h;
        }
    }

    /// <summary>
    /// 姿态检测关键点信息
    /// </summary>
    public class KeyPoint
    {
        // 关键点名称 (COCO 17个关键点)
        public static readonly string[] KeypointNames = new[]
        {
        "nose", "left_eye", "right_eye", "left_ear", "right_ear",
        "left_shoulder", "right_shoulder", "left_elbow", "right_elbow",
        "left_wrist", "right_wrist", "left_hip", "right_hip",
        "left_knee", "right_knee", "left_ankle", "right_ankle"
        };

        /// <summary>
        /// 关键点X坐标
        /// </summary>
        public float X { get; set; }

        /// <summary>
        /// 关键点Y坐标
        /// </summary>
        public float Y { get; set; }

        /// <summary>
        /// 关键点置信度
        /// </summary>
        public float Visibility { get; set; }

        /// <summary>
        /// 关键点名称
        /// </summary>
        public string Name { get; set; }
    }
}
