# CMP1138 (Foundations of Programming) - Assessment 2

## Task Description
You will be provided with an intentionally faulty C# program. The purpose and intended behaviour of the program are described in the specification included with the supplied source code.

The program contains a mixture of:

- syntax and compilation errors;
- runtime errors;
- logic errors;
- inadequate or poorly structured input/output handling;
- other defects that may prevent it from satisfying the supplied specification.

Your task is to:

- Debug and correct the supplied program
    - Correct the syntax, runtime and logic errors that you identify.
    - Use the Visual Studio debugger to investigate the program.
    - Ensure that the corrected program satisfies the behaviour specification provided with the source code.
    - Ensure that the program does not terminate because of unhandled invalid or unexpected user input.

- Implement appropriate error handling
    - Validate user input where appropriate.
    - Handle invalid, unexpected or out-of-range values safely.
    - Ensure that the program behaves reliably in normal, boundary and invalid-input cases.

- Write unit tests
    - Create a separate MSTest or NUnit test project containing at least six meaningful unit tests for the corrected program.
    - Your tests should:
        - cover normal operation;
        - include boundary and invalid cases;
        - test more than one area of functionality;
        - contain appropriate assertions;
        - build and run successfully.
    - Substantially duplicated tests will not necessarily demonstrate additional testing coverage.

- Provide debugging evidence
    - Submit a short report explaining the debugging and testing process. The report should include:
        - relevant screenshots showing the use of Visual Studio debugging facilities, such as breakpoints, stepping, watch values or exception information;
        - brief explanations of the defects investigated and how they were corrected;
        - an explanation of how selected unit tests validate the corrected behaviour.

### Important requirements
The intended behaviour stated in the supplied source code forms part of the assessment specification. 
You must retain the supplied public class names and public method signatures, including method names, parameter types and return types. You may modify the implementation of these methods and may add additional methods where appropriate.

The corrected program may be evaluated using staff-authored automated tests as well as the tests included in your submission. Automated tests will assess whether the program satisfies the supplied behaviour specification. Alternative implementations are acceptable where they retain the required public interface and produce the required behaviour.

## Code Specification

### Equipment and Daily Loan Charge
```
"Camera": 300p per day
"Tripod": 150p per day
"Audio Recorder": 250p per day
```

### Rules
- Equipment selection is case-insensitive and ignores leading/trailing spaces.
- A loan lasts 1 to 7 days inclusive.
- Accepted payment tokens (pence): 500, 200, 100, 50.
- The user inserts tokens until the total paid is at least the loan charge.
- Any overpayment is returned using the fewest possible accepted tokens.
- Invalid selections, non-numeric input, negative values, unsupported tokens, and storage limits must be handled without crashing.
- Exact payment must produce "No refund due".
- A refund value of zero or less should produce an empty array.
- The fixed payment store can hold 20 tokens; attempts to exceed this capacity must be rejected safely.

> Important: keep the public method names and signatures unchanged as your solution will be partly evaluated by unit tests defined by us, in addition to the unit tests you will write. You may add private helper methods.

> Important: read the briefing and CRG documents for details on marking criteria, expectations, what and how to submit, allowed uses of AI, etc.
