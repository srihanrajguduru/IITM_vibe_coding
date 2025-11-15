using System.Collections.Generic;
using UnityEngine;

public class PoliceManager : MonoBehaviour
{
    public List<PoliceController> policeUnits;

    public void StartChase()
    {
        foreach (var police in policeUnits)
        {
            police.StartChase();
        }
    }

    public void EndChase()
    {
        foreach (var police in policeUnits)
        {
            police.EndChase();
        }
    }
}
