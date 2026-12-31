using GameCore.Map;

namespace GameCore.Persistence.Validation
{
    public interface IWorldRestoreValidator
    {
        void Validate(World world);
    }
}
