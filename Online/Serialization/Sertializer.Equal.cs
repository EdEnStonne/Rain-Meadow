using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace RainMeadow
{
    public partial class Serializer
    {
        public static bool EqualHalf(float? f1, float? f2)
            => f1 is null 
                ? f2 is null 
                : f2 is not null && EqualHalf((float)f1, (float)f2);
        public static bool EqualHalf(float f1, float f2)
            => Mathf.FloatToHalf(f1) == Mathf.FloatToHalf(f2);
        public static bool EqualHalf(Vector2? v1, Vector2? v2)
            => v1 is null 
                ? v2 is null 
                : v2 is not null && EqualHalf((Vector2)v1, (Vector2)v2);
        public static bool EqualHalf(Vector2 v1, Vector2 v2)
            => Mathf.FloatToHalf(v1.x) == Mathf.FloatToHalf(v2.x)
                && Mathf.FloatToHalf(v1.y) == Mathf.FloatToHalf(v2.y);

        public static bool EqualEvenlyCut8Bits(float a, float b, float min, float max)
            => Utils.FloatToEvenlyCut8Bits(a, min, max) == Utils.FloatToEvenlyCut8Bits(b, min, max);
        public static bool EqualEvenlyCut16Bits(float a, float b, float min, float max)
            => Utils.FloatToEvenlyCut16Bits(a, min, max) == Utils.FloatToEvenlyCut16Bits(b, min, max);
        public static bool EqualEvenlyCut32Bits(float a, float b, float min, float max)
            => Utils.FloatToEvenlyCut32Bits(a, min, max) == Utils.FloatToEvenlyCut32Bits(b, min, max);

        public static bool EqualEvenlyCut8Bits(Vector2 u, Vector2 v)
            => Utils.UnitVectorTo8BitsAngle(u) == Utils.UnitVectorTo8BitsAngle(v);
        public static bool EqualEvenlyCut16Bits(Vector2 u, Vector2 v)
            => Utils.UnitVectorTo16BitsAngle(u) == Utils.UnitVectorTo16BitsAngle(v);
        public static bool EqualEvenlyCut32Bits(Vector2 u, Vector2 v)
            => Utils.UnitVectorTo32BitsAngle(u) == Utils.UnitVectorTo32BitsAngle(v);

        public static bool EqualByteUnsigned(float? f1, float? f2)
            => f1 is null 
                ? f2 is null 
                : f2 is not null && EqualByteUnsigned((float)f1, (float)f2);
        public static bool EqualByteUnsigned(float f1, float f2)
            => Utils.PositiveFloatToByte(f1) == Utils.PositiveFloatToByte(f2);
        public static bool EqualByteSigned(float? f1, float? f2)
            => f1 is null 
                ? f2 is null 
                : f2 is not null && EqualByteSigned((float)f1, (float)f2);
        public static bool EqualByteSigned(float f1, float f2)
            => Utils.SignedFloatToByte(f1) == Utils.SignedFloatToByte(f2);
        public static bool EqualByteNorm(Vector2? f1, Vector2? f2)
            => f1 is null 
                ? f2 is null 
                : f2 is not null && EqualByteNorm((Vector2)f1, (Vector2)f2);
        public static bool EqualByteNorm(Vector2 f1, Vector2 f2)
            => Utils.PositiveFloatToByte(f1.magnitude) == Utils.PositiveFloatToByte(f2.magnitude);
        public static bool EqualHalfNorm(Vector2? f1, Vector2? f2)
            => f1 is null 
                ? f2 is null 
                : f2 is not null && EqualHalfNorm((Vector2)f1, (Vector2)f2);
        public static bool EqualHalfNorm(Vector2 f1, Vector2 f2)
            => EqualHalf(f1.magnitude, f2.magnitude);

        public static bool EqualSerialization(Dictionary<int, List<string>> dict1, Dictionary<int, List<string>> dict2)
        {
            if (dict1.Count != dict2.Count) return false;
            foreach (var item in dict1)
            {
                if (!dict2.ContainsKey(item.Key)) return false;
                if (!item.Value.SequenceEqual(dict2[item.Key])) return false;
            }
            return true;
        }
    }
}