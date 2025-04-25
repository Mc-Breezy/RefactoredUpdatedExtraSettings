using GameData;
using LevelGeneration;

namespace RefactoredUpdatedExtraSettings
{
    public struct ZoneIndex : IEquatable<ZoneIndex>
    {
        public eDimensionIndex Dimension;
        public LG_LayerType Layer;
        public eLocalZoneIndex Zone;

        public override bool Equals(object? obj)
        {
            return obj is ZoneIndex index && Equals(index);
        }

        public bool Equals(ZoneIndex other)
        {
            return Dimension == other.Dimension &&
                   Layer == other.Layer &&
                   Zone == other.Zone;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Dimension, Layer, Zone);
        }

        public override string ToString() => $"{Dimension} | {Layer} | {Zone}";

        public ZoneIndex(eDimensionIndex dimIndex, LG_LayerType layer, eLocalZoneIndex zone) 
        {
            Dimension = dimIndex;
            Layer = layer;
            Zone = zone;
        }
    }
}
