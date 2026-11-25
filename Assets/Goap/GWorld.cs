using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GWorld
{
    private static readonly GWorld instance = new GWorld();
    private static WorldStates world;

    private Queue<GameObject> patients = new Queue<GameObject>();

    static GWorld()
    {
        world = new WorldStates();
    }

    private GWorld()
    {
    }

    public static GWorld Instance
    {
        get { return instance; }
    }

    public WorldStates GetWorld()
    {
        return world;
    }

    public void AddPatient(GameObject patient)
    {
        patients.Enqueue(patient);
    }

    public GameObject RemovePatient()
    {
        if (patients.Count == 0)
            return null;

        return patients.Dequeue();
    }
}