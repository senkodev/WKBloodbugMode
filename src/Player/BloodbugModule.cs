using System;
using UnityEngine;

namespace BloodbugMode
{
    // https://docs.unity3d.com/ScriptReference/SerializeReference.html
    [Serializable]
    public class BloodbugModule : PerkModule
    {
        [NonSerialized]
        private BloodbugController controller;

        public override void Initialize(Perk p, bool firstTime)
        {
            base.Initialize(p, firstTime);
            GameObject body = ENT_Player.GetPlayer().gameObject;
            controller = body.GetComponent<BloodbugController>();
            if (controller == null || !controller.Stay())
            {
                controller = body.AddComponent<BloodbugController>();
            }
        }

        public override void OnDestroy(Perk p)
        {
            if (controller != null)
            {
                controller.Leave();
            }
        }
    }
}
