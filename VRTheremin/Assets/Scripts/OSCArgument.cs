using System;
using System.Text;
using UnityEngine;

public class OSCArgument
{
    // Not all types supported by OSC are currently supported in this implementation
    public enum OSCValueType
    {
        Int32 = 'i',
        Float32 = 'f',
        String = 's',
        Char = 'c',
        True = 'T',
        False = 'F'
    }

    private OSCValueType valueType;
    private char typeChar;
    private byte[] valueAsBytes;

    /// <summary>
    /// Creates an OSC argument from value
    /// </summary>
    /// <param name="value">Int32 value</param>
    public OSCArgument(int value)
    {
        this.valueType = OSCValueType.Int32; // Set value type
        this.valueAsBytes = BitConverter.GetBytes(value); // Convert value to byte array
        if (BitConverter.IsLittleEndian) Array.Reverse(valueAsBytes); // Make sure bytes are in big endian order
        this.typeChar = (char)OSCValueType.Int32; // Set type char
    }

    /// <summary>
    /// Creates an OSC argument from value
    /// </summary>
    /// <param name="value">Float32 value</param>
    public OSCArgument(float value)
    {
        this.valueType = OSCValueType.Float32; // Set value type
        this.valueAsBytes = BitConverter.GetBytes(value); // Convert value to byte array
        if (BitConverter.IsLittleEndian) Array.Reverse(valueAsBytes); // Make sure bytes are in big endian order
        this.typeChar = (char)OSCValueType.Float32; // Set type char
    }

    /// <summary>
    /// Creates an OSC argument from value
    /// </summary>
    /// <param name="value">String value</param>
    public OSCArgument(string value)
    {
        this.valueType = OSCValueType.String; // Set value type
        this.valueAsBytes = ToOSCString(value); // Convert value to OSCString
        this.typeChar = (char)OSCValueType.String; // Set type char
    }

    /// <summary>
    /// Creates an OSC argument from value
    /// </summary>
    /// <param name="value">Char value</param>
    public OSCArgument(char value)
    {
        this.valueType = OSCValueType.Char; // Set value type
        this.valueAsBytes = new byte[4]; // Convert value to byte array
        byte[] b = BitConverter.GetBytes(value);
        if (BitConverter.IsLittleEndian) Array.Reverse(b); // Make sure bytes are in big endian order
        b.CopyTo(this.valueAsBytes, 0);
        this.valueAsBytes[2] = (byte)0x00; // Set bytes 3
        this.valueAsBytes[3] = (byte)0x00; // and 4 to null
        this.typeChar = (char)OSCValueType.Char; // Set type char
    }

    /// <summary>
    /// Creates an OSC argument from value
    /// </summary>
    /// <param name="value">Boolean value</param>
    public OSCArgument(bool value)
    {
        // Set value type and type char
        if (value)
        {
            this.valueType = OSCValueType.True;
            this.typeChar = (char)OSCValueType.True;
        }
        else
        {
            this.valueType = OSCValueType.False;
            this.typeChar = (char)OSCValueType.False;
        }
        this.valueAsBytes = new byte[0];
    }

    /// <summary>
    /// Get value lengt in bytes (with padding to make length divisible by 4 bytes)
    /// </summary>
    /// <returns>Length in bytes</returns>
    public int GetLength()
    {
        return this.valueAsBytes.Length;
    }

    /// <summary>
    /// Returns the OSC Type tag character for this type of argument
    /// </summary>
    /// <returns>OSC Type tag character</returns>
    public char GetTypeChar()
    {
        return this.typeChar;
    }

    /// <summary>
    /// Returns the value of this argument as bytes (with padding)
    /// </summary>
    /// <returns>The value with padding</returns>
    public byte[] GetValueAsBytes()
    {
        return this.valueAsBytes;
    }


    /// <summary>
    /// Converts string to byte array and pads with null bytes until amount of bits is a multiple of 32
    /// </summary>
    /// <param name="str">String to be converted</param>
    /// <returns></returns>
    public static byte[] ToOSCString(string str)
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
