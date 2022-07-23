[YamlDotNet](https://github.com/aaubry/YamlDotNet) is a .NET library for YAML.
YamlDotNet provides low level parsing and emitting of [YAML](http://www.yaml.org/)
as well as a high level object model similar to XmlDocument.
A serialization library is also included that allows to read and write objects from and to YAML streams.

Currently, YamlDotNet supports [version 1.1 of the YAML specification](http://yaml.org/spec/1.1/).

## What is YAML?

YAML, which stands for "YAML Ain't Markup Language",
is described as "a human friendly data serialization standard for all programming languages".
Like XML, it allows to represent about any kind of data in a portable, platform-independent format.
Unlike XML, it is "human friendly", which means that it is easy for a human to read or produce a valid YAML document.

## The YamlDotNet library

The library has now been successfully used in multiple projects and is considered fairly stable.

## Installing

Just install the [YamlDotNet NuGet package](http://www.nuget.org/packages/YamlDotNet/):

```
PM> Install-Package YamlDotNet
```

If you need signed assemblies, install the [YamlDotNet.Signed NuGet package](http://www.nuget.org/packages/YamlDotNet.Signed/) instead:

```
PM> Install-Package YamlDotNet.Signed
```

YamlDotNet is also available on the [Unity Asset Store](https://assetstore.unity.com/packages/tools/integration/yamldotnet-for-unity-36292).

There is also a continuous integration project configured on AppVeyor where
you can download the binaries:

* [YamlDotNet ![Build status](https://ci.appveyor.com/api/projects/status/x85wtxbrtckwbo3p/branch/master)](https://ci.appveyor.com/project/aaubry/yamldotnet)

## License

The software is released under the [MIT License](https://github.com/aaubry/YamlDotNet/blob/master/LICENSE.txt).
Before using this software, you should read the license, but basically,
you are allowed to use the code in any kind of project, commercial or not,
provided that you redistribute the license with the software.

If you use this software, I will apreciate if you let me know, but that
is not a requirement.

## Documentation

The documentation is a work in progress. Here is what is currently covered:

- An [overview of the library's organization](Overview).
- [How to use the serialization](Serialization) facilities to convert objects from and to YAML.

The [samples page](Samples) contains some code samples that illustrate how to use the library for various use cases.

Usage questions about YamlDotNet should be asked on
[StackOverflow](http://stackoverflow.com/questions/tagged/yamldotnet),
and tagged with [yamldotnet](http://stackoverflow.com/tags/yamldotnet/info).

A list of selected questions can be consulted in
[Frequently Asked Questions](http://aaubry.net/pages/frequently-asked-questions.html).

[Information about the build and release process can be found here.](BuildAndRelease)
