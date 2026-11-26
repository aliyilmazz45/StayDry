using UnityEngine;

namespace StayDry.World
{
    public sealed class StreetSegment : MonoBehaviour
    {
        [SerializeField,Min(.1f)] private float length=4;
        [SerializeField,Min(.1f)] private float walkwayWidth=3.6f;
        [SerializeField,Min(.1f)] private float roadWidth=3.2f;
        [SerializeField] private Transform entry;
        [SerializeField] private Transform exit;
        public float Length=>length;
        public float WalkwayWidth=>walkwayWidth;
        public float RoadWidth=>roadWidth;
        public Transform Entry=>entry;
        public Transform Exit=>exit;
    }
}
