using UnityEngine;

namespace StayDry.Input
{
    public sealed class SafeAreaControls : MonoBehaviour
    {
        [SerializeField] private RectTransform area;
        [SerializeField] private RectTransform controls;
        private Rect lastSafe;
        private Vector2 lastSize;
        private void LateUpdate()
        {
            if(area==null||controls==null||Screen.width<=0||Screen.height<=0)return;
            var safe=Screen.safeArea;
            if(safe!=lastSafe)
            {
                area.anchorMin=new Vector2(safe.xMin/Screen.width,safe.yMin/Screen.height);
                area.anchorMax=new Vector2(safe.xMax/Screen.width,safe.yMax/Screen.height);
                area.offsetMin=area.offsetMax=Vector2.zero;lastSafe=safe;
            }
            var size=area.rect.size;if(size==lastSize)return;lastSize=size;
            float scale=Mathf.Min(1,size.x/500f,size.y/430f);controls.localScale=Vector3.one*scale;
        }
    }
}
