using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraController : MonoBehaviour
{
    // Variabel untuk menyimpan posisi dan rotasi target (Pemain) yang akan diikuti
    Transform target;

    // Variabel yang dibutuhkan oleh fungsi SmoothDamp untuk menyimpan kecepatan pergerakan kamera saat ini
    Vector3 velocity = Vector3.zero;

    // Menampilkan slider di Unity Inspector dengan rentang 0 hingga 1.
    // Variabel ini menentukan seberapa halus/lama jeda waktu kamera saat menyusul target.
    [Range(0, 1)]
    public float smoothTime;

    // Jarak (offset) antara kamera dan target agar kamera tidak berada tepat di dalam tubuh pemain.
    // Catatan: Biasanya ditulis 'positionOffset', tapi 'positionOffsite' tetap bisa berfungsi.
    public Vector3 positionOffsite;


    // Awake dipanggil paling awal saat game baru dimulai (sebelum method Start)
    private void Awake()
    {
        // Mencari objek di dalam game yang memiliki Tag "Player", lalu mengambil komponen Transform-nya
        target = GameObject.FindGameObjectWithTag("Player").transform;
    }

    // LateUpdate dipanggil setiap frame, tetapi selalu dieksekusi SETELAH Update() selesai.
    // Sangat disarankan untuk pergerakan kamera agar kamera baru bergerak setelah pemain selesai bergerak di frame tersebut.
    private void LateUpdate()
    {
        Vector3 targetPosition = new Vector3(
            target.position.x,
            target.position.y,
            -10f
        );

        transform.position = Vector3.SmoothDamp(
            transform.position,
            targetPosition,
            ref velocity,
            smoothTime
        );
    }
}