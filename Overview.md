# Overview

YamlDotNet is organized into three main namespaces:

- **YamlDotNet.Core**  
  Provides the basic building blocks to parse and emit YAML streams. The [Parser](Core.Parser.md) and the [Scanner](Core.Scanner.md) work together to tranform a YAML text file into a sequence of events. The [Emitter](Core.Emitter.md) performs the opposite, producing a YAML text file from a sequence of events.

- [**YamlDotNet.Serialization**](Serialization.md)  
  Contains the [Deserializer](Serialization.Deserializer.md) and [Serializer](Serialization.Serializer.md) that can map an object graph from/to a YAML document, respectively. Most of the users of the library will want to use these.

- **YamlDotNet.RepresentationModel**  
  Offers an alternative model to manipulate YAML documents, that exposes the entire semantics of the [YAML Representation Graph](https://yaml.org/spec/1.2/spec.html#id2763754).

![Overview](out/diagrams/architecture/High-level.svg)

## Design Principles

This project attempts to follow the [SOLID](https://en.wikipedia.org/wiki/SOLID) principles. The aim is to have highly maintainable code that can be easily extended, and that is composed of small parts that can be recombined to address use cases.
