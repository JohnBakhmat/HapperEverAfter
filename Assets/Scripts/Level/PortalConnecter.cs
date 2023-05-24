using System.Linq;

using Object;

using UnityEngine;

namespace Level {
    public class PortalConnecter : MonoBehaviour
    {
        public void PortalConnectionPhase()
        {
            var portals = GameObject.FindGameObjectsWithTag("Portal").ToList().Shuffle();

            portals.ForEach(portal =>
            {
                var identity = portal.GetComponent<EntityIdentity>();
                var roomId = identity.RoomId;

                var target = portals
                    .Where(p => p.GetComponent<Portal>().IsConnected == false)
                    .Where(p => p.GetComponent<EntityIdentity>().RoomId != roomId)
                    .Where(p => p != portal)
                    .FirstOrDefault();

                if (target != null)
                {
                    var portalComponent = portal.GetComponent<Portal>();
                    var targetComponent = target.GetComponent<Portal>();

                    portalComponent.Connect(targetComponent);
                    targetComponent.Connect(portalComponent);
                }
            });
        }
    }
}
