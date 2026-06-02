using System.Collections.Generic;
using UnityEngine;

namespace Player
{
    public class PlayerComponents
    {
        public GameObject PlayerGameObject { get; }
        public List<SpriteRenderer> SpriteRenderers { get; }
        public Transform FirePoint { get; }
        public GameObject RedZoneObject { get; }
        public GameObject ProjectilePrefab { get; }

        public PlayerComponents(GameObject player, List<SpriteRenderer> renderers, Transform firePoint, GameObject redZone, GameObject projectilePrefab)
        {
            PlayerGameObject = player;
            SpriteRenderers = renderers;
            FirePoint = firePoint;
            RedZoneObject = redZone;
            ProjectilePrefab = projectilePrefab;
        }
    }
}