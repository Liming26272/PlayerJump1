using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Nama script camera
public class CameraController : MonoBehaviour
{
    // =========================
    // TARGET PLAYER
    // =========================

    // Menyimpan transform (posisi) player
    Transform target;

    // =========================
    // SMOOTH CAMERA
    // =========================

    // Dipakai oleh SmoothDamp untuk menghitung gerakan halus kamera
    Vector3 velocity = Vector3.zero;

    // Slider di Inspector dari 0 - 1
    // Semakin kecil = kamera makin cepat mengikuti
    // Semakin besar = kamera makin halus/lambat
    [Range(0, 1)]
    public float smoothTime;

    // Offset / jarak kamera dari player
    // Contoh:
    // X = 0
    // Y = 1
    // Z = -10
    public Vector3 positionOffsite;

    // =========================
    // AWAKE
    // =========================

    // Dipanggil pertama kali saat game dimulai
    private void Awake()
    {
        // Cari object yang memiliki tag "Player"
        // lalu ambil Transform nya
        target = GameObject.FindGameObjectWithTag("Player").transform;
    }

    // =========================
    // LATE UPDATE
    // =========================

    // LateUpdate dipakai untuk camera follow
    // supaya player bergerak dulu,
    // baru kamera mengikuti
    private void LateUpdate()
    {
        // Menentukan posisi tujuan kamera
        // Posisi player + offset kamera
        Vector3 targetPosition = target.position + positionOffsite;

        // Membuat kamera bergerak halus menuju player
        transform.position = Vector3.SmoothDamp(

            // Posisi kamera sekarang
            transform.position,

            // Posisi tujuan kamera
            targetPosition,

            // Variabel kecepatan smooth
            ref velocity,

            // Tingkat kehalusan kamera
            smoothTime
        );
    }
}