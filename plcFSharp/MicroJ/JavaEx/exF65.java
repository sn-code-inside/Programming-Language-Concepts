// Check of Type.isSubtype
class S { S f(S s) { return s; } }
class T extends S {
  void f(S s) { }           // Type error because void is not subtype of S
}

class Main { void main() { } }
