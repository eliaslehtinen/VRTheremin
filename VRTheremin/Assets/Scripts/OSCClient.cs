using UnityEngine;
using System.Net.Sockets;
using System.Runtime.CompilerServices;
using System.Text;
using Unity.Collections;
using System;

/// <summary>
/// Utility class for sending Open Sound Control (OSC) messages to a server over UDP
/// </summary>
public class OSCClient : MonoBehaviour
{
    public int port; // Port number of OSC server
    public string hostname; // Hostname of OSC server
    private UdpClient udpClient; // UDP client for sending packets

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Create UDP client for sending packets
        udpClient = new UdpClient(hostname, port);
        Debug.Log("OSCClient connected to " + hostname + ":" + port);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    /// <summary>
    /// Sends an OSC message to the server defined by port and hostname.
    /// </summary>
    /// <param name="oscAddress">OSC Address string like "/a/b/c"</param>
    /// <param name="arguments">OSC Message arguments (values)</param>
    public void SendOSCMessage(string oscAddress, float[] arguments)
    {
        // Message: Address + TypeTagString + Arguments
        // Create Type Tag String
        string typeTag = ",";

        // Create bytearray from arguments
        byte[] argumentBytes = new byte[arguments.Length * 4]; // Each 32bit float is 4 bytes

        for (int i = 0; i < arguments.Length; i++)
        {
            // Add type tag to type tag string
            typeTag += "f"; // 'd' means a 32 bit float type argument
            // Add float bytes to argumentBytes
            byte[] b = BitConverter.GetBytes(arguments[i]);
            if (BitConverter.IsLittleEndian) Array.Reverse(b);
            b.CopyTo(argumentBytes, i * 4); // Copy first 4 bytes to [0,1,2,3] and the next to [4,5,6,7] ...
        }

        // Pad Type Tag String with null
        byte[] typeTagOSCString = ToOSCString(typeTag);

        // Combine Type Tag String with content
        byte[] content = new byte[typeTagOSCString.Length + argumentBytes.Length];
        typeTagOSCString.CopyTo(content, 0); // Add type tag string
        argumentBytes.CopyTo(content, typeTagOSCString.Length); // Add arguments

        // Send message
        SendOSCMessage(oscAddress, content);
        //Debug.Log("Sent: " + oscAddress + " " + content.ToString());
    }

    private void SendOSCMessage(string oscAddress, byte[] content)
    {
        // Message: Address|TypeTagString|Arguments
        byte[] addressBytes = ToOSCString(oscAddress); // Convert address to bytes with padding
        byte[] bytes = new byte[addressBytes.Length + content.Length]; // Create array for UDP packet bytes
        
        addressBytes.CopyTo(bytes, 0); // Copy address to bytes array
        content.CopyTo(bytes, addressBytes.Length); // Copy content to bytes array

        udpClient.Send(bytes, bytes.Length); // Send UDP datagram
    }

    /// <summary>
    /// Converts string to byte array and pads with null bytes until amount of bits is a multiple of 32
    /// </summary>
    /// <param name="str">String to be converted</param>
    /// <returns></returns>
    private byte[] ToOSCString(string str)
    {
        byte[] strBytes = Encoding.UTF8.GetBytes(str); // String to UTF-8 bytes
        int padding = (4 - ((strBytes.Length + 1) % 4)) % 4; // How many bytes do we need to add to make the number of bits a multiple of 32
        byte[] bytes = new byte[strBytes.Length + 1 + padding];
        strBytes.CopyTo(bytes, 0);// Copy string bytes to bytes array
        // Add null bytes to pad strBytes to make it's length in bits a multiple of 32
        for (int i = strBytes.Length; i < bytes.Length; i++)
        {
            bytes[i] = (byte)0x00;
        }

        return bytes;
    }
}
