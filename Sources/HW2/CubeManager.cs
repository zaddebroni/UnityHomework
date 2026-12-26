using System.Threading.Tasks;
using Unity.Jobs;
using UnityEngine;
using UnityEngine.Jobs;

public struct UpdateRotationJob : IJobParallelForTransform
{
    public float Speed;
    public float DeltaTime;
    public float JumpTime;
    public float JumpHeight;

    public void Execute(int index, TransformAccess transform)
    {
        Vector3 p = transform.position;
        float phase = p.x * 1.3f + p.z * 2.8f;
        p.y = JumpHeight * Mathf.Abs(Mathf.Sin(JumpTime + phase));
        transform.position = p;

        transform.rotation *= Quaternion.AngleAxis(Speed * DeltaTime, Vector3.left);
    }
}

public class CubeManager : MonoBehaviour
{
    RotationMonday[] ourCubes;

    TransformAccessArray transforms;

    public float rotationSpeed;
    [Min(0)] public float jumpHeight = 1.5f;
    [Min(0)] public float jumpSpeed = 2.5f;

    float jumpTime;

    void OnEnable()
    {
        ourCubes = GameObject.FindObjectsByType<RotationMonday>(FindObjectsSortMode.None);

        transforms = new TransformAccessArray(ourCubes.Length);
        foreach (var cube in ourCubes)
            transforms.Add(cube.transform);
    }

    void OnDisable()
    {
        transforms.Dispose();
    }

    // Update is called once per frame
    void Update()
    {
        jumpTime += Time.deltaTime * jumpSpeed;

        var computeJob = new UpdateRotationJob()
        {
            Speed = rotationSpeed,
            DeltaTime = Time.fixedDeltaTime,
            JumpTime = jumpTime,
            JumpHeight = jumpHeight
        };

        computeJob.Schedule(transforms).Complete();

        // foreach (var r in ourCubes)
        //     r.UpdateFromManager();
    }
}
