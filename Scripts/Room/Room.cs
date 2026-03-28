using System.Collections.Generic;
using UnityEngine;
public class Room : MonoBehaviour
{
    //Terminal Interactables
    List<IHackable> termInters;
    BoxCollider2D roomCollider;
    bool containsTerminal;

    private void Start()
    {
        roomCollider = GetComponent<BoxCollider2D>();
        termInters = new List<IHackable>();
        GetAllHackables();
    }

    public List<IHackable> GetTermInters()
    {
        //Returns all IHackables in said room
        Debug.Log("Gave hackables");
        return termInters;
    }

    public int TotalNetworkDevices()
    {
        if (containsTerminal)
            return (termInters.Count + 1);
        else
            return termInters.Count;
    }

    public void TerminalHere()
    {
        containsTerminal = true;
    }

    private void GetAllHackables()
    {
        Vector2 origin = new Vector2(transform.position.x, transform.position.y);
        float length = transform.localScale.y * roomCollider.size.y, width = transform.localScale.x * roomCollider.size.x;
        foreach(Collider2D collider in Physics2D.OverlapBoxAll(origin, new Vector2(width, length), 0))
        {
            IHackable hackable = collider.GetComponent<IHackable>();
            if(hackable != null)
            {
                Debug.Log("Hackable found: " + collider.name);
                termInters.Add(hackable);
            }
            else
            {
                Debug.Log("Hackable not found in: " + collider.name);
            }
        }
    }
}
