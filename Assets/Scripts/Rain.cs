using System.Collections.Generic;
using UnityEngine;
using System.Collections;
using System;
public class Rain : MonoBehaviour
{
    public Light dirLight;
    private ParticleSystem _ps;
    private bool _isRain = false;

    private void Start()
    {
        _ps = GetComponent<ParticleSystem>();

        StartCoroutine(Weather());
    }
    private void Update() {
        if (_isRain && dirLight.intensity >0.1f)
        {
            LightIntensity(-1);
        }
        else if (!_isRain && dirLight.intensity <0.5f)
        {
            LightIntensity(1);
        }
    }

    private void LightIntensity(float mult)
    {
        dirLight.intensity +=0.1f*Time.deltaTime * mult;
    }

    IEnumerator Weather()
    {
        while (true)
        {
            yield return new WaitForSeconds(UnityEngine.Random.Range(10.0f,15.0f));

            if (_isRain)
            {
                _ps.Stop();
            }
            else
            {
                _ps.Play();
            }
            _isRain = !_isRain;
        }
    }
}