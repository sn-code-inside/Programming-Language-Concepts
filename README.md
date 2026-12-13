# Programming Language Concepts

## Welcome

<img src="./plc3rd/plc-3rd-cover.png" align="right" width="200">

Welcome to the repository for the supporting files to the book
Programming Language Concepts (PLC), Third Edition.

The book covers basic concepts such as abstract and concrete syntax;
functional, object oriented and imperative programming languages;
interpretation, stack machines, compilation, type checking, garbage
collection, and real machine code, as well as the more advanced topics
on polymorphic types, type inference using unification, co- and
contravariant types, continuations, and backwards code generation with
on-the-fly peephole optimization. 

The book uses a functional programming language (F#) as metalanguage
to present all concepts and examples, and thus has an operational
flavour, enabling practical experiments and exercises.

Programming Language Concepts covers practical construction of lexers
and parsers, but not regular expressions, automata and grammars, which
are well covered elsewhere. It discusses the design and technology of
Java and C# to strengthen students' understanding of these widely used
languages.

The examples present several interpreters and compilers for toy
languages, including compilers for a small but usable subset of C,
abstract machines, a garbage collector, and ML-style polymorphic type
inference. Each chapter has exercises. Complete example source files,
lecture slides and other materials are available below.

The second edition added a synthesis chapter that presented a full
compiler from micro-SML, a subset of the functional language Standard
ML, to an abstract machine, and a chapter that described a simple
compiler from micro-C to real machine code.  

This third edition adds two new synthesis chapters that describe
micro-Java, a subset of Java, its type checking and its compilation
for an abstract machine. The various abstract machines have been
unified into one, called micro-VM. We have reduced the number of
programming tools and now use only cross-platform tools such as Java,
dotnet, F#, and clang. The chapter on compilation of micro-C to real
machine code now describes and uses the Arm64 architecture instead of
x86, and the neater Arm64 instruction set is used in all machine code
examples.

[Table of contents for the third edition.](./plc3rd/tableofcontents.pdf)

## Code Structure

Each chapter refers to what files and directories are used for the
topic. All code resides in directory
[`plcFSharp`](./plcFSharp/README.md).

## Platform Dependencies

The example code work on Linux, MacOS and Windows platforms, see
[Platform Dependencies](./plcFSharp/README.md)

## Lecture Slides

Some example lecture slides are included as supporting material, see
[Lecture Slides](./plc3rd/slides/README.md)


## Bibliographic data, third edition (2027)

[Peter Sestoft](https://raspi.itu.dk/~sestoft/), [Niels
      Hallenberg](https://www.linkedin.com/in/nielshallenberg/) :
      Programming Language Concepts, Third edition, [Springer
      Undergraduate Topics in Computer
      Science](http://www.springer.com/series/7592) </a>. The [book's
      page](https://link.springer.com/book/9783032385789) at
      Springer.

Order it from
[Amazon.com](https://www.amazon.com/Programming-Language-Concepts-Undergraduate-Computer/dp/3032385784/ref=sr_1_11?crid=35842EQWPK0ZS&dib=eyJ2IjoiMSJ9.oFDbMo7hsUApkfu4AB4AwmgCZT-_z-SJ9dap81KpD8g8vRdUipp-up1Ui7VO2o2KVupFN0Cmj4dvh8OgbNPQ-HbaeZLaMy0qKzdd7HDqnTzW1oflZUfsg8bIpnBlCQVN1sSv1N0zN1OMFy3XJ2Gecl5PhWWvfKHANMChlBCad9KuQW7IrGCWPFGteW-fq8YxLArG-vPvW5aMtsooFDj3H6QyJD_3IyEyX2Cnhp-wcXY.TWEvPqfjBLYCpFXpBTWasusWTijWfuDafXcCVR-STGg&dib_tag=se&keywords=programming+language+concepts&qid=1797148134&sprefix=programming+language+concepts%2Caps%2C241&sr=8-11) 
or
[Amazon.de](https://www.amazon.de/-/da/Programming-Language-Concepts-Undergraduate-Computer/dp/3032385784/ref=sr_1_6?crid=2V0JM20FS37XC&dib=eyJ2IjoiMSJ9.dm411zl839DjTGHMvca65N_eC5KfxcYxLdzoCRzTPERe-ldZ8iprhgISjOubo0A_xQTsUPklmsI9eVmcQw3MVnWDQG97B3OSUlcT49BtfOVvy8ywdu8wjFEN75mY5kS0FM806kHrOTe7yxV6xluwupX0FWcA0-vr5m_X2UMdqetgrSks2L3MqgavugoG3f3kZi84ZjS3hH7uYRFThnJXZKfx8FXWSkkhIG35-RLBbsc.QxPUCINtGx0qQCTrps9aZKOvMof6TfECGhR38UiB8ac&dib_tag=se&keywords=programming+language+concepts&qid=1797147718&sprefix=programming+language+concepts+%2Caps%2C169&sr=8-6)
or
[Amazon.co.uk](https://www.amazon.co.uk/Programming-Language-Concepts-Undergraduate-Computer/dp/3032385784/ref=sr_1_7?crid=208T06ZT5YBCG&dib=eyJ2IjoiMSJ9.gZANZRW3UPxEBcg1jMIbpwz_S6rdUvtO5Om4KrUbXAPh3-ykQI7cLXt-1QePyedaLnlHwUiI87DTPmjbMrhGsTosQp3WlJMav_ZB6qyxoG4CZ_mg5fYyenaHyqls3FLFr721PalShsO2NRPvYbNlCFNktwDM5OtCcgoFGK_iG7jsar-RqhuBdfJcaeETWaRKUOWwWx3PGpNOeNHwIFq3sFfVg-JllE1svEnSzjFVtHo.sAdilwLUfxuqyD_DsHOXnydczi5gxq2r_mTbDLZjIX0&dib_tag=se&keywords=programming+language+concepts&qid=1797148080&sprefix=programming+language+concept%2Caps%2C218&sr=8-7)
or straight from
[Springer](https://link.springer.com/book/9783032385789#overview).

[Errata for the third edition](plc3rd/errata3rd.md).


## Bibliographic data, second edition (2017)

[Peter Sestoft](https://raspi.itu.dk/~sestoft/) :
      Programming Language Concepts, Second edition, with a chapter by
      Niels Hallenberg, [Springer Undergraduate Topics in Computer
      Science](http://www.springer.com/series/7592) </a> xv + 341
      pages.  ISBN 978-3-319-60788-7. September 2017. The [book's
      page]( http://www.springer.com/gp/book/9783319607887) at
      Springer.

Order it from
[Amazon.com](https://www.amazon.com/Programming-Language-Concepts-Undergraduate-Computer-ebook/dp/B075BGDD4P)
or
[Amazon.de](https://www.amazon.de/Programming-Language-Concepts-Undergraduate-Computer/dp/331960788X)
or straight from
[Springer](http://www.springer.com/gp/book/9783319607887).


## Bibliographic data, first edition (2012)

[Peter Sestoft](https://raspi.itu.dk/~sestoft/) :
    Programming Language Concepts, [Springer Undergraduate Topics in
    Computer Science](http://www.springer.com/series/7592). xiv + 278
    pages.  ISBN 978-1-4471-4155-6. July 2012. The [book's
    page](http://www.springer.com/computer/swe/book/978-1-4471-4155-6)
    at Springer.

