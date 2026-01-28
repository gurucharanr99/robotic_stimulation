using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RobotController : MonoBehaviour
{
    [SerializeField] private WheelCollider FLC;
    [SerializeField] private WheelCollider FRC;
    [SerializeField] private WheelCollider RLC;
    [SerializeField] private WheelCollider RRC;

    [SerializeField] private Transform FLT;
    [SerializeField] private Transform FRT;
    [SerializeField] private Transform RLT;
    [SerializeField] private Transform RRT;

    [SerializeField] private Transform FRS;
    [SerializeField] private Transform L1S;
    [SerializeField] private Transform L2S;
    [SerializeField] private Transform L3S;
    [SerializeField] private Transform R1S;
    [SerializeField] private Transform R2S;
    [SerializeField] private Transform R3S;
    [SerializeField] private Transform ORS;

    private Rigidbody robot_controller;
    private WheelCollider[] carWheelColliders;
    private Transform[] carWheelTransforms;

    private float carEngPower, carbrkPower;
    private float carKaAngX;
    private float currentCarVelocity;

    private void Start()
    {
        robot_controller = GetComponent<Rigidbody>();
        SensorOrientations();

        carWheelColliders = new WheelCollider[] { FLC, FRC, RLC, RRC };
        carWheelTransforms = new Transform[] { FLT, FRT, RLT, RRT };
    }

    private void FixedUpdate()
    {
        MotorEnergy();

        if (!IsLayer(L3S, 25, 9) || !IsLayer(R3S, 25, 9))
        {
            if (!IsLayer(L3S, 25, 9)) MakeTurn(0.25f);
            if (!IsLayer(R3S, 25, 9)) MakeTurn(-0.25f);
        }
        else if (!IsLayer(L2S, 25, 9) ^ !IsLayer(R2S, 25, 9))
        {
            MakeTurn((!IsLayer(L2S, 25, 9) && IsLayer(R2S, 25, 9)) ? 0.5f : -0.5f);
        }
        else if (IsLayer(L1S, 15, 10) || IsLayer(R1S, 15, 10))
        {
            MakeTurn(IsLayer(L1S, 15, 10) ? 0.4f : -0.4f);
        }
        else
        {
            MakeTurn(0);
        }

        EjectPower();
        NeedForSpeed();
        AllwheelPositioning();
    }

    private void MotorEnergy()
    {
        if (carKaAngX < 45 && currentCarVelocity > 2)
        {
            carEngPower = 0;
            carbrkPower += 100;
        }
        else if (currentCarVelocity < 4 && carEngPower < 300)
        {
            carEngPower += 1;
            carbrkPower = 0;
        }
        else if (currentCarVelocity > 5 && carEngPower > 0)
        {
            carEngPower -= 10;
        }

        if (carKaAngX > 51 && currentCarVelocity < 4)
        {
            carEngPower = 500;
            carbrkPower = 0;
        }
    }

    private void EjectPower()
    {
        foreach (WheelCollider wheel in carWheelColliders)
        {
            wheel.motorTorque = carEngPower;
            wheel.brakeTorque = carbrkPower;
        }
    }

    private bool IsLayer(Transform startPoint, float shootDistance, int layerTargeted)
    {
        return Physics.Raycast(
            startPoint.position,
            startPoint.TransformDirection(Vector3.forward),
            shootDistance,
            1 << layerTargeted
        );
    }

    private void MakeTurn(float temporary)
    {
        FLC.steerAngle = temporary * 40;
        FRC.steerAngle = temporary * 40;
    }

    private void NeedForSpeed()
    {
        carKaAngX = ORS.eulerAngles.x;
        currentCarVelocity = robot_controller.velocity.magnitude;
    }

    private void SensorOrientations()
    {
        float s1x = 0, s1y = 15, s1z = 0;
        float s2x = 5, s2y = 14, s2z = 0;
        float s3x = 14, s3y = 58, s3z = 0;
        float osx = 50, osy = 180, osz = 0;

        L1S.Rotate(s1x, -s1y, s1z);
        R1S.Rotate(s1x, s1y, s1z);

        L2S.Rotate(s2x, -s2y, s2z);
        R2S.Rotate(s2x, s2y, s2z);

        L3S.Rotate(s3x, -s3y, s3z);
        R3S.Rotate(s3x, s3y, s3z);

        FRS.Rotate(25, 0, 0);
        ORS.Rotate(osx, osy, osz);
    }

    private void AllwheelPositioning()
    {
        for (int i = 0; i < 4; i++)
        {
            Vector3 whlPlacement;
            Quaternion whlRotate;
            carWheelColliders[i].GetWorldPose(out whlPlacement, out whlRotate);
            carWheelTransforms[i].position = whlPlacement;
            carWheelTransforms[i].rotation = whlRotate;
        }
    }
}
