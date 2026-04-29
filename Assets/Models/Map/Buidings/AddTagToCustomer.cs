using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AddTagToCustomer : MonoBehaviour
{
    public string buildName;
    public List <CustomerCall> customer = new List<CustomerCall>();

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Customer"))
        {
            CustomerCall temp = other.GetComponent<CustomerCall>();
            if (temp != null && !customer.Contains(temp))
            {
                temp.address = buildName;
                customer.Add(temp);
            }
        }
    }
}
