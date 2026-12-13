// Check of Type.isSubtype
class S { void f(S s) { } }
class T extends S {
  S f(S s) { return null; }           // Type error because S is not subtype of void
}

class Main { void main() { } }
