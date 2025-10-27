using System.Collections;
using System.Collections.Generic;
using UnityEngine;

using System.Net.Sockets;
using System.Threading;
using System.Text;
using System.Net;

public class HandleReceiver : MonoBehaviour
{
    UdpClient client;
    Thread receiveThread;

    public Transform player;
    public Transform playerCam;
    public float yawMultiplier = 1.0f;
    public float pitchMultiplier = 1.0f;

    float yaw = 0f;
    float pitch = 0f;

    void Start()
    {
        client = new UdpClient(5052);
        receiveThread = new Thread(new ThreadStart(ReceiveData));
        receiveThread.IsBackground = true;
        receiveThread.Start();
    }

    void ReceiveData()
    {
        IPEndPoint remoteEndPoint = new IPEndPoint(IPAddress.Any, 0);
        while (true)
        {
            try
            {
                byte[] data = client.Receive(ref remoteEndPoint);
                string text = Encoding.UTF8.GetString(data);
                string[] parts = text.Split(',');
                if (parts.Length == 2)
                {
                    float.TryParse(parts[0], out yaw);
                    float.TryParse(parts[1], out pitch);
                }
            }
            catch { }
        }
    }

    void Update()
    {
        // Xoay theo hướng đầu
        // Đổi dấu nếu xoay ngược
        player.localEulerAngles = new Vector3(0, -yaw * yawMultiplier, 180);
        playerCam.localEulerAngles = new Vector3(-pitch * pitchMultiplier, 0, 0);
    }

    void OnApplicationQuit()
    {
        if (receiveThread != null) receiveThread.Abort();
        client.Close();
    }
}
