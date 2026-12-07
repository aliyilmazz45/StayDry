using System;
using System.Collections.Generic;
using UnityEngine;
namespace StayDry.World
{
    public sealed class PrefabPool : IDisposable
    {
        private readonly Transform root;
        private readonly Transform staging;
        private readonly int capacity;
        private readonly Dictionary<GameObject,Stack<GameObject>> free=new Dictionary<GameObject,Stack<GameObject>>();
        private readonly Dictionary<GameObject,GameObject> source=new Dictionary<GameObject,GameObject>();
        private readonly Dictionary<GameObject,int> counts=new Dictionary<GameObject,int>();
        private readonly HashSet<GameObject> leased=new HashSet<GameObject>();
        private bool disposed;
        public int CreatedCount=>source.Count;
        public int LeasedCount=>leased.Count;
        public int AvailableFor(GameObject prefab)=>capacity-(counts.TryGetValue(prefab,out var n)?n:0)+(free.TryGetValue(prefab,out var stack)?stack.Count:0);
        public PrefabPool(Transform root,int capacityPerPrefab)
        {
            if(root==null)throw new ArgumentNullException(nameof(root));if(capacityPerPrefab<1)throw new ArgumentOutOfRangeException(nameof(capacityPerPrefab));this.root=root;capacity=capacityPerPrefab;
            var dormant=new GameObject("PoolStaging");dormant.SetActive(false);staging=dormant.transform;staging.SetParent(root,false);
        }
        public void Prewarm(GameObject prefab,int count)
        {
            if(disposed)throw new ObjectDisposedException(nameof(PrefabPool));if(prefab==null)throw new ArgumentNullException(nameof(prefab));
            if(!free.TryGetValue(prefab,out var stack)){stack=new Stack<GameObject>(count);free.Add(prefab,stack);counts.Add(prefab,0);}
            int target=Math.Min(capacity,count);
            while(counts[prefab]<target)
            {
                var instance=UnityEngine.Object.Instantiate(prefab,staging);instance.SetActive(false);instance.transform.SetParent(root,false);source.Add(instance,prefab);counts[prefab]++;stack.Push(instance);
            }
        }
        public bool TryRent(GameObject prefab,out GameObject instance)
        {
            if(disposed)throw new ObjectDisposedException(nameof(PrefabPool));if(prefab==null)throw new ArgumentNullException(nameof(prefab));instance=null;
            if(!free.TryGetValue(prefab,out var stack)){stack=new Stack<GameObject>();free.Add(prefab,stack);counts.Add(prefab,0);}
            if(stack.Count>0)instance=stack.Pop();
            else
            {
                if(counts[prefab]>=capacity)return false;
                // An active source must never run OnEnable before its owner, identity and pose are configured.
                instance=UnityEngine.Object.Instantiate(prefab,staging);instance.SetActive(false);instance.transform.SetParent(root,false);source.Add(instance,prefab);counts[prefab]++;
            }
            leased.Add(instance);return true;
        }
        public bool Return(GameObject instance)
        {
            if(disposed||instance==null||!leased.Remove(instance))return false;
            instance.SetActive(false);instance.transform.SetParent(root,false);free[source[instance]].Push(instance);return true;
        }
        public void Dispose()
        {
            if(disposed)return;disposed=true;
            foreach(var go in source.Keys)if(go!=null){go.SetActive(false);if(Application.isPlaying)UnityEngine.Object.Destroy(go);else UnityEngine.Object.DestroyImmediate(go);}
            free.Clear();source.Clear();counts.Clear();leased.Clear();
            if(staging!=null){if(Application.isPlaying)UnityEngine.Object.Destroy(staging.gameObject);else UnityEngine.Object.DestroyImmediate(staging.gameObject);}
        }
    }
}
