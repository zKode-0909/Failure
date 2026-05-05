using UnityEngine;

public class AttackStrategy : IActionStrategy
{
    public bool CanPerform => true;
    public bool Complete { get; private set; }

    public AttackStrategy() { 
    
    }


}
