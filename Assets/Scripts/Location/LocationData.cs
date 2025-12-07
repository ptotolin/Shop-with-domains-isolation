using UnityEngine;

namespace Location
{
    [CreateAssetMenu(fileName = "Location", menuName = "Location / Location data")]
    public class LocationData : ScriptableObject
    {
        public string Location;
    }
}