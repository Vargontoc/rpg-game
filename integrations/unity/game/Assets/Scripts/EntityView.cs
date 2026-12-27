using UnityEngine;
using GameCore.Entities;

public class EntityView : MonoBehaviour
{
    [SerializeField]
    private PositionAuthority positionAuthority = PositionAuthority.Core;

    public Entity BoundEntity { get; private set; }

    public void Bind(Entity entity)
    {
        BoundEntity = entity;
        SyncTransform();
    }

    private void LateUpdate()
    {
        if (positionAuthority == PositionAuthority.Core)
        {
            SyncTransform();
        }
    }

    public void SyncTransform()
    {
        if(BoundEntity != null)
        {
            var pos = BoundEntity.Transform.Position;
            transform.position = new Vector3(pos.X, pos.Y, pos.Z);

            var rot = BoundEntity.Transform.Rotation;
            transform.rotation = new Quaternion(rot.X, rot.Y, rot.Z, rot.W);

            var scale = BoundEntity.Transform.Scale;
            transform.localScale = new Vector3(scale.X, scale.Y, scale.Z);
        }
    }

    public void SyncPositionToCore()
    {
        if (BoundEntity != null)
        {
            var position = transform.position;
            BoundEntity.Transform.Position = new GameCore.Mathematics.Vector3(
                position.x,
                position.y,
                position.z);
        }
    }
}
