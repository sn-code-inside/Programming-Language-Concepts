# Compiling and running the micro-C to Arm64 compiler

Chapter 16 describes real machine code in the form of assembly code in
the Arm64 instruction set, and show how to compile micro-C programs to
such code instead of bytecode for our own abstract stack machine.  We
also see that the call stack layouts of both real and abstract
machines are actually very similar.  Executing micro-C programs
translated into real machine code will be much faster, both because it
avoids the interpretive overhead incurred by the abstract machine, and
because it uses machine registers instead of the stack for expression
evaluation.

You need the folder `Arm64`.

To assemble, link and run Arm64 assembly programs, see
`assembly/README`.

## Build the Arm64-generating micro-C compiler and use it

There are three steps

1. Build the micro-C Arm64 compiler.
2. Compile micro-C example programs.
3. Assemble, link and run compiled examples.

### Build the register-based micro-C to Arm64 compiler

```bash
dotnet build
```

### Compile micro-C example programs to Arm64 assembly

Use the command-line compiler:

```bash
dotnet run --project microccarm64.fsproj Arm64Ex/ex11.c 
```

This should output something like:

```bash
Micro-C register-based Arm64 compiler v 0.0.0.1 of 2026-02-16
Compiling Arm64Ex/ex11.c to Arm64Ex/ex11.s
```

### Assemble, link and run the compiled examples

#### On Linux

```bash
clang -Wall -c driver.c
```

```bash
clang Arm64Ex/ex11.s driver.o -o Arm64Ex/try11
```

```bash
./Arm64Ex/try11 8
```

#### On MacOS

```bash
clang -Wall -c driver.c
```

```bash
clang -arch arm64 Arm64Ex/ex11.s driver.o -o Arm64Ex/try11
```

```bash
./Arm64Ex/try11 8
```

#### On MS Windows with Arm64

Note: Your Windows computer must have an `Arm64`processor.  Intel
architectures such as `x86`, `x86_64` and `Amd64` will not work with
these micro-C for Arm64 examples.

If you have installed `msys` and `clang` as described in [Platform
Dependencies](../../README.md), you can call `clang` on the command
line (in the `clangarm64` prompt) exactly as shown for Linux above,
and on the same generated assembly files (ex11.s and so on).

## Micro-C Test Suite on Arm64

Micro-C on Arm64 includes an automated test suite located in:

```bash
Arm64Ex/test.fsx
```

The test suite contains micro-C test programs. Program
arguments and expected output are specified in the `test.fsx` file.

Running the test suite expects the driver (`driver.c`) build as explained above. 

Run the test suite from the `Arm64Ex` directory:

```bash
dotnet fsi test.fsx
```

```bash
Compiling file ex01.c

10 9 8 7 6 5 4 3 2 1 

Used 0.003 s

Compiling file ex03.c

0 1 2 3 4 5 6 7 8 9 
Used 0.005 s

Compiling file ex04.c

1 1 2 6 24 120 720 5040 40320 362880 
Used 0.005 s

Compiling file ex05.c

...

ex20.c: OK
ex20.c: OK
ex21.c: OK
ex22.c: OK
ex24.c: OK
ex25.c: OK
ex26.c: OK
ex27.c: OK
```

The test script:

- compiles and runs all example programs except `ex02.c` and `ex23.c`. The two programs prints actual memory addresses which differ over runs.
- compares each execution with the expected output.
- summarizes the results at the end.
- works across multiple Arm64 platforms.

> **Note:** The test suite is relatively slow because it launches
    external system processes to compile and execute each program.

