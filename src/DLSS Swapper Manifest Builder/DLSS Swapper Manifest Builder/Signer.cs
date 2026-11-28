using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace DLSS_Swapper_Manifest_Builder;

internal static class Signer
{
    public static string PrivatePem => Path.Combine("..", "..", "..", "..", "manifest_private.pem");
    internal static ManifestSignature CreateManifestSignature(string path)
    {
        if (File.Exists(PrivatePem) == false)
        {
            throw new Exception($"Could not find private key {PrivatePem}");
        }

        using (var fileStream = File.OpenRead(path))
        {
            return CreateManifestSignature(fileStream);
        }
    }

    internal static ManifestSignature CreateManifestSignature(Stream stream)
    {
        if (File.Exists(PrivatePem) == false)
        {
            throw new Exception($"Could not find private key {PrivatePem}");
        }

        using (var ecdsa = ECDsa.Create())
        {
            var pemData = File.ReadAllText(PrivatePem);
            ecdsa.ImportFromPem(pemData);
         
            var signature = ecdsa.SignData(stream, HashAlgorithmName.SHA256);

            return new ManifestSignature()
            {
                Signature = Convert.ToBase64String(signature),
                SignedDate = DateTime.UtcNow,
            };
        }
    }
}
