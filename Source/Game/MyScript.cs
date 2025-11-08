using FlaxEngine;
using FlaxEngine.Networking;
using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.ComponentModel.DataAnnotations;
using System.IO;
using System.Linq;

namespace Game;

public enum PrepType
{
    Test
}

public enum DashType
{
    Test
}

public enum SlashType
{
    Test
}

public class ActionQueueSynchronizer : Script
{

    public override void OnStart()
    {
        NetworkManager.StartClient();
        NetworkReplicator.AddObject(this);
        SendConfirmedActionsToServer();
    }


    [NetworkRpc(Server = true)]
    // Switch to action queue
    private void SendConfirmedActionsToServer(
        string[] prepActionTitleArray, TestPrepActionParams[] prepActionParamArray,
        string[] moveActionTitleArray, MoveActionParams[] moveActionParamArray,
        string[] dashActionTitleArray, DashActionParams[] dashActionParamArray,
        string[] slashActionTitleArray, TestSlashActionParams[] slashActionParamArray,
        NetworkRpcParams rpc = new NetworkRpcParams())
    {

    }

    public void SendConfirmedActionsToServer()
    {
        ActionParams testBaseStruct = new ActionParams(Guid.Empty, [new Vector3()], 0, 0, 0, 0);

        string[] prepNames = ["Bear Trap", "Deploy PrepObject"];
        TestPrepActionParams[] testPrepActionParams = [new TestPrepActionParams(testBaseStruct, 0), new TestPrepActionParams(testBaseStruct, 0)];
        string[] moveNames = ["Move", "Move"];
        MoveActionParams[] testMoveActionParams = [new MoveActionParams(testBaseStruct), new MoveActionParams(testBaseStruct)];
        string[] dashNames = ["Shoulder Roll", "Dash Move Title"];
        DashActionParams[] testDashActionParams = [new DashActionParams(testBaseStruct, 0, 0f, Vector3.Zero, Guid.Empty), new DashActionParams(testBaseStruct, 0, 0f, Vector3.Zero, Guid.Empty)];
        string[] slashNames = ["Trick Arrow", "Basic Attack", "Default Skill Title"];
        TestSlashActionParams[] testSlashActionParams = [new TestSlashActionParams(testBaseStruct, 0), new TestSlashActionParams(testBaseStruct, 0)];

        SendConfirmedActionsToServer(
            prepNames,
            testPrepActionParams,
            moveNames,
            testMoveActionParams,
            dashNames,
            testDashActionParams,
            slashNames,
            testSlashActionParams
            );
    }
}

// "base" struct
public struct ActionParams : INetworkSerializable
{
    public Guid characterID;
    public Vector3[] actionInputs;
    public uint maxRange;
    public uint rootDuration;
    public uint slowDuration;
    public float slowAmount;

    public ActionParams(
        Guid characterID,
        Vector3[] actionInputs,
        uint maxRange,
        uint rootDuration,
        uint slowDuration,
        float slowAmount
        )
    {
        this.characterID = characterID;
        this.actionInputs = actionInputs;
        this.maxRange = maxRange;
        this.rootDuration = rootDuration;
        this.slowDuration = slowDuration;
        this.slowAmount = slowAmount;
    }

    public void Deserialize(NetworkStream stream)
    {
        characterID = stream.ReadGuid();
        int length = stream.ReadInt32();
        actionInputs = new Vector3[length];
        for (int i = 0; i < length; i++)
        {
            actionInputs[i] = stream.ReadVector3();
        }
        maxRange = stream.ReadUInt32();
        rootDuration = stream.ReadUInt32();
        slowDuration = stream.ReadUInt32();
        slowAmount = stream.ReadSingle();
    }

    public void Serialize(NetworkStream stream)
    {
        stream.WriteGuid(characterID);
        stream.WriteInt32(actionInputs.Length);
        for (int i = 0; i < actionInputs.Length; i++)
        {
            stream.WriteVector3(actionInputs[i]);
        }
        stream.WriteUInt32(maxRange);
        stream.WriteUInt32(rootDuration);
        stream.WriteUInt32(slowDuration);
        stream.WriteSingle(slowAmount);
    }
}


public struct TestPrepActionParams : INetworkSerializable
{
    public ActionParams actionParams;
    public PrepType prepType;
    public Prefab correspondingPrefab;
    public uint damage;
    public bool interruptsMovement;

    public TestPrepActionParams(
        Guid characterID,
        Vector3[] actionInputs,
        uint maxRange,
        uint rootDuration,
        uint slowDuration,
        float slowAmount,
        PrepType prepType,
        Prefab correspondingPrefab = null,
        uint damage = 150,
        bool interruptsMovement = true
        )
    {
        actionParams.characterID = characterID;
        actionParams.actionInputs = actionInputs;
        actionParams.maxRange = maxRange;
        actionParams.rootDuration = rootDuration;
        actionParams.slowDuration = slowDuration;
        actionParams.slowAmount = slowAmount;

        this.prepType = prepType;
        this.correspondingPrefab = correspondingPrefab;
        this.damage = damage;
        this.interruptsMovement = interruptsMovement;
    }

    public TestPrepActionParams(
        ActionParams actionParams,
        PrepType prepType,
        Prefab correspondingPrefab = null,
        uint damage = 150,
        bool interruptsMovement = true
        ) : this(
             actionParams.characterID,
             actionParams.actionInputs,
             actionParams.maxRange,
             actionParams.rootDuration,
             actionParams.slowDuration,
             actionParams.slowAmount,
             prepType,
             correspondingPrefab,
             damage,
             interruptsMovement
            )
    {

    }

    public void Serialize(NetworkStream stream)
    {
        actionParams.Serialize(stream);
        stream.WriteInt32((int)prepType);
        stream.WriteString("Content\\Prefabs\\ActionArtifacts\\ActionArtifactPrototypes\\Deployment.prefab\""
        );
        stream.WriteUInt32(damage);
        stream.WriteBoolean(interruptsMovement);
    }

    public void Deserialize(NetworkStream stream)
    {
        actionParams.Deserialize(stream);
        prepType = (PrepType)stream.ReadInt32();
        string prefabPath = stream.ReadString();
        damage = stream.ReadUInt32();
        interruptsMovement = stream.ReadBoolean();
    }
}


public struct MoveActionParams : INetworkSerializable
{
    public ActionParams actionParams;

    public MoveActionParams(
        Guid characterID,
        Vector3[] actionInputs,
        uint maxRange,
        uint rootDuration,
        uint slowDuration,
        float slowAmount
        )
    {
        actionParams.characterID = characterID;
        actionParams.actionInputs = actionInputs;
        actionParams.maxRange = maxRange;
        actionParams.rootDuration = rootDuration;
        actionParams.slowDuration = slowDuration;
        actionParams.slowAmount = slowAmount;
    }

    public MoveActionParams(
        ActionParams actionParams
        ) : this(
             actionParams.characterID,
             actionParams.actionInputs,
             actionParams.maxRange,
             actionParams.rootDuration,
             actionParams.slowDuration,
             actionParams.slowAmount
            )
    {

    }

    public void Serialize(NetworkStream stream)
    {
        actionParams.Serialize(stream);
    }

    public void Deserialize(NetworkStream stream)
    {
        actionParams.Deserialize(stream);
    }
}


public struct DashActionParams : INetworkSerializable
{
    public ActionParams actionParams;
    public DashType dashType;
    public float speed;
    public Vector3 direction;
    public Guid colliderID;

    public DashActionParams(
        Guid characterID,
        Vector3[] actionInputs,
        uint maxRange,
        uint rootDuration,
        uint slowDuration,
        float slowAmount,
        DashType dashType,
        float speed,
        Vector3 direction,
        Guid colliderID
        )
    {
        actionParams.characterID = characterID;
        actionParams.actionInputs = actionInputs;
        actionParams.maxRange = maxRange;
        actionParams.rootDuration = rootDuration;
        actionParams.slowDuration = slowDuration;
        actionParams.slowAmount = slowAmount;

        this.dashType = dashType;
        this.speed = speed;
        this.direction = direction;
        this.colliderID = colliderID;
    }

    public DashActionParams(
        ActionParams actionParams,
        DashType dashType,
        float speed,
        Vector3 direction,
        Guid colliderID
        ) : this(
             actionParams.characterID,
             actionParams.actionInputs,
             actionParams.maxRange,
             actionParams.rootDuration,
             actionParams.slowDuration,
             actionParams.slowAmount,
             dashType,
             speed,
             direction,
             colliderID
            )
    {

    }

    public void Serialize(NetworkStream stream)
    {
        actionParams.Serialize(stream);
        stream.WriteInt32((int)dashType);
        stream.WriteSingle(speed);
        stream.WriteVector3(direction);
        stream.WriteGuid(colliderID);
    }

    public void Deserialize(NetworkStream stream)
    {
        actionParams.Deserialize(stream);
        dashType = (DashType)stream.ReadInt32();
        speed = stream.ReadSingle();
        direction = stream.ReadVector3();
        colliderID = stream.ReadGuid();
    }
}


public struct TestSlashActionParams : INetworkSerializable
{
    public ActionParams actionParams;
    public SlashType slashType;
    public Prefab correspondingPrefab;
    public uint damage;

    public TestSlashActionParams(
        Guid characterID,
        Vector3[] actionInputs,
        uint maxRange,
        uint rootDuration,
        uint slowDuration,
        float slowAmount,
        SlashType slashType,
        Prefab correspondingPrefab = null,
        uint damage = 150
        )
    {
        actionParams.characterID = characterID;
        actionParams.actionInputs = actionInputs;
        actionParams.maxRange = maxRange;
        actionParams.rootDuration = rootDuration;
        actionParams.slowDuration = slowDuration;
        actionParams.slowAmount = slowAmount;

        this.slashType = slashType;
        this.correspondingPrefab = correspondingPrefab;
        this.damage = damage;
    }

    public TestSlashActionParams(
        ActionParams actionParams,
        SlashType slashType,
        Prefab correspondingPrefab = null,
        uint damage = 150
        ) : this(
             actionParams.characterID,
             actionParams.actionInputs,
             actionParams.maxRange,
             actionParams.rootDuration,
             actionParams.slowDuration,
             actionParams.slowAmount,
             slashType,
             correspondingPrefab,
             damage
            )
    {

    }

    public void Serialize(NetworkStream stream)
    {
        actionParams.Serialize(stream);
        stream.WriteInt32((int)slashType);
        stream.WriteString("Content\\Prefabs\\ActionArtifacts\\ActionArtifactPrototypes\\Projectile.prefab\""
        );
        stream.WriteUInt32(damage);
    }

    public void Deserialize(NetworkStream stream)
    {
        actionParams.Deserialize(stream);
        slashType = (SlashType)stream.ReadInt32();
        string prefabPath = stream.ReadString();
        damage = stream.ReadUInt32();
    }
}
