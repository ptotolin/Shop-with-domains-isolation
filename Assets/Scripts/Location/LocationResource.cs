using System;
using Core;

namespace Location
{
    [Serializable]
    public class LocationResource : BaseResource<LocationData>
    {
        public override string Name => "Location";

        public override string DisplayValue => Value.Location;

        public LocationResource(LocationData location)
        {
            Value = location;
        }

        public override bool CanAdd()
        {
            return false;
        }
    }
}