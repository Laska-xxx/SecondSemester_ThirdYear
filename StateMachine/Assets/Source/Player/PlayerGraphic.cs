using System.Collections.Generic;
using UnityEngine;

namespace Player
{
    public class PlayerGraphic : MonoBehaviour
    {
        [field:SerializeField] public List<SpriteRenderer> SpriteRenderers { get; private set; }
    }
}