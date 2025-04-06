using System.Collections.Generic;
using UnityEngine;

namespace Zoomies
{
    public class ObjectPool : MonoBehaviour
    {
        [SerializeField] private Pillar pillarPrefab;

        private List<Pillar> pillars = new();

        public void AddToPool(Pillar pillar)
        {
            pillar.Reset();
            pillars.Add(pillar);
        }

        public Pillar GetPillar(Transform spawnPoint)
        {
            Pillar pillar;
            if (pillars.Count == 0) 
            {
                pillar = Instantiate(pillarPrefab, spawnPoint);
            }
            else{
                pillar = pillars[0];
                pillars.RemoveAt(0);
            }
            return pillar;
        }
    }
}