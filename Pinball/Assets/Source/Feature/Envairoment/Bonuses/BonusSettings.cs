using System;
using UnityEngine;

namespace Feature.Envairoment.Bonuses
{
    [Serializable]
    public struct BonusSettings
    {
        public int ScoreValue;
        public float Scale;
        public Material Material;
    }
}