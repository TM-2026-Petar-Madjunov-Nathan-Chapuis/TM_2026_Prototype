
using System;
using System.Collections;
using System.IO;
using UnityEngine;

public static class CameraSaveCapture
{
    public static IEnumerator CameraCapture(int textureWidth, int textureHeight, Camera camera, string filepath)
    {
        yield return new WaitForEndOfFrame();

        RenderTexture old = camera.targetTexture;

        RenderTexture photo = new RenderTexture(textureWidth, textureHeight, 24);
        camera.targetTexture = photo;
        camera.Render();

        camera.targetTexture = old;

        Texture2D texture = new Texture2D(textureWidth, textureHeight, TextureFormat.RGB24, false);

        RenderTexture previous = RenderTexture.active;

        RenderTexture.active = photo; //sets the render texture "to be worked with"
        texture.ReadPixels(new Rect(0, 0, textureWidth, textureHeight), 0, 0); //will read into RenderTexture.active
        texture.Apply();

        RenderTexture.active = previous; //restore old

        File.WriteAllBytes(filepath, texture.EncodeToPNG());

        UnityEngine.Object.Destroy(texture);
        photo.Release();
    }
}