using System.Security.Cryptography;

public static class RsaKeyStore
{
    // Replace this with your actual private key
    private const string FixedPrivateKey = "<RSAKeyValue><Modulus>u/9HwLLaGVaKlWQg8eRd1IG67ee+97E5yeFNqb/AJwJ8zTcYUmKttprW4yfO+7z5KYdfKxWSeMxT96yX/nHWZR6nYGKWY8wq98F+livBjit8Cy41/+n3JQC0aCFdOga0euIHEwICtghrsLLr27cLcOa4gaL2LdC7D+stJPUd0GBCShuBkruCu9xTnX8g9On/zopY6VX8Lbw2C/RvIlxdtZAxFaYjNoO+KnWbakOKCpRxnRdFns6JYzdOvf15K4vz6EyDFpae+OuKX6AedxF/tuM2APP7VtDjdDrbGLVqRatEt8MTwTAtYaDARsXJCg+U70P+VD2WIipdpWqMqhyHHQ==</Modulus><Exponent>AQAB</Exponent><P>8/VyDKL213lpt+Jd7j8ziLIzhI7OTncXKEcqrKGbZKE2KyTbgknfjSIb2mb3c7+tUhdBUc8tkmmgtuOMYg3Snz50h1J5nRz3R3nw+ZV3g2fxmlVx95nkcs1rCEXfwUpbfrFaaSM+BZHsDTEySB2etSb6uldOKCX48NwINfZpA+M=</P><Q>xUa6p1P1/4Ycy6hqjoR+84JUHjrw1yZ0p35ij0xqn5ez1FEbMSyre/Rd6GhtLbbKg3aTj3W3f1M9Mc4XoNdwA2bZXHic70OfAggVKbtXq7sSOIhEQYjl434LXgVT2/ZVdTWNmh2C0LZq7y4LfOyv5XmtMcLGvUpnARKXkRc4OP8=</Q><DP>0ycaM73JkO7Rhgsz6cZiQGqdFJrWDiwdqwsN8KVf7lVqoSUhqT9vcqSXHw4IF/NLfMYMD1cWxqcOJ74D/8qfBp30FjxYbphnn0H4RM4Nx3rsLvzNy9UzWfpaLars5EwLrTisXFvYjtGiUjjGoIyilYDLewWd7DoRoceQg8RnWKk=</DP><DQ>nKOlb1k+Wa7eTGMkgJb5ylYwfnRkaSESvS+gCJIvkxq8YhgoVCpY2ypUKkZIcmTSdgH/9ogMtF+ell5C6qZFPZ47dq4aRezWY6GRVDp5yVTXieXA9JxDlReu5O+r/1qfzlpAXh+SkDBXxiQ0YPP6UmYDvCAg94oNMY/WoxDhxnc=</DQ><InverseQ>jvGB546vSuYeyftZhjvk2Oc/1ywAFZp2awlnFT9TZmVjWcUQ9613kWzGgqv+t0Zg5C799cvKJ28czEAVuYP+9Kd9Je/Caoq7uZaEyPTVLf0N43GgCUOS0z673/lX0xAJM4RhXQp7foxkIlyoKPduxZ6NFXROWCGgnau/CACj7XM=</InverseQ><D>cdvujRrFVMtBK7F08ouo+GeJ20ScOE+x/D7kVoa3zeiHxZI0vNDe/NVSiEk35udQ0IIYdXOfPmIiCMMTWxt/CcdC//E1vEOPUnZyQGlH1N8pRWw7cD83W8XNfbOXTul4rWPvfOee1LjM4Du89VkrKLnTzU/xYVYltUJuGRALeoOG5lVXWaIWCP7AAlVzpAtHPSOfQgqM8M8fYkxmirAxinjtXRVXzSDIKs5BJasTmYCqU+OV+46W1L0YPSqBo5gMC1NDDusGWBRqMMxte4J2YtjMpi9lSzUckTBKvZx7myQvhg7nM6I7UimG6NdL9L3f23RS5b53JXa/PfoZLOjO0Q==</D></RSAKeyValue>";

    public static string GetPrivateKey()
    {
        return FixedPrivateKey;
    }

    public static string GetPublicKey()
    {
        using (var rsa = new RSACryptoServiceProvider())
        {
            rsa.FromXmlString(FixedPrivateKey);
            return rsa.ToXmlString(false);
        }
    }
}