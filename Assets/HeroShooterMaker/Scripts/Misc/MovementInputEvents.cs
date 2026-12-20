using UnityEngine;
using HeroShooterMaker.Character;

namespace HeroShooterMaker.CharacterEvents
{
    //add all event types for possible playable character movement related events here

    //jumping related
    public struct PlayerJump{
        public CharCore playerIdentity;
    }

    public struct PlayerLandOnGround{
        public CharCore playerIdentity;
    }

    public struct PlayerGrounded{
        public CharCore playerIdentity;
        public bool grounded;
    }


    //moving related
    public struct PlayerMove{
        public CharCore playerIdentity;
        public bool moving;
    }

}
