// Example ex09.sml converted to F\#
// Run with
//   dotnet fsi ex09.fsx

let rec f x = if x < 0 then g 4 else f (x-1)
and g x = x  

printfn "%d" (f 2)

(* Below shows that you can also leave out rec in Standard ML
   and get same behaviour as in F#

val f = fn x => x + 1;
val f = fn x => f x;

val result = f 41;   (* result = 42 *)

*)   
