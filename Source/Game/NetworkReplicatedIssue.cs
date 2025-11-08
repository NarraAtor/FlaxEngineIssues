using FlaxEngine;
using FlaxEngine.Networking;
using System;
using System.Collections.Generic;

namespace Game;

/// <summary>
/// NetworkProtocolEnum Script.
/// 
/// Tracks whether the game is running in peer to peer mode or client server mode.
/// </summary>
public enum NetworkProtocolEnum
{
    Peer2Peer,
    ClientServer,
    Unknown
}

/// <summary>
/// NetworkReplicatedIssue Script.
/// </summary>
public class NetworkReplicatedIssue : Script
{
    [NetworkReplicated]
    public NetworkProtocolEnum Protocol { get; set; }
    bool test = false;
    bool testInput = false;

    /// <inheritdoc/>
    public override void OnEnable()
    {
        NetworkReplicator.EnableLog = true;
        // Here you can add code that needs to be called when script is enabled (eg. register for events)
        NetworkReplicator.AddObject(this);
    }

    /// <inheritdoc/>
    public override void OnUpdate()
    {
        if (Input.GetKey(KeyboardKeys.C) && !testInput)
        {
            NetworkManager.StartClient();
            testInput = true;
        }

        if (Input.GetKey(KeyboardKeys.S) && !testInput)
        {
            NetworkManager.StartServer();
            testInput = true;
        }

        if (NetworkManager.IsServer)
        {
            switch (NetworkManager.Mode)
            {
                case NetworkManagerMode.Server:
                    Protocol = NetworkProtocolEnum.ClientServer;
                    break;
                case NetworkManagerMode.Host:
                    Protocol = NetworkProtocolEnum.Peer2Peer;
                    break;
                case NetworkManagerMode.Offline:
                    Protocol = NetworkProtocolEnum.Unknown;
                    break;
            }
        }
        
        if (test == false && Protocol != NetworkProtocolEnum.Unknown)
        {
            Debug.Log(Protocol);
            test = true;
        }
    }
}
