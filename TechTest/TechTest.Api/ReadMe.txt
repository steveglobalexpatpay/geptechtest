# Global Mobility Assignment Management - Technical Test

## Task: Implement a Simple Approval Workflow

-Overview
- Create a multi-step payment approval workflow for global mobility assignments.
- Use assignment mock service to get assignment details.
- Use fx rate mock service to simulate currency conversion if needed.
- Complete the missing parts in the provided codebase, if necessary create new api endpoints to support the workflow.

- The workflow should include:
  1. Payment Request Submission
  2. Manager Approval
  3. Final Payroll Processing


-Hints:
- Use memory storage or a simple database to track assignments and their approval status.
- Implement endpoints create a payment for assignment, and approve/reject payments.


-Technical Skills:
•	Clean, readable .NET 8 code
•	Proper use of dependency injection
•	API design best practices (RESTful endpoints)
•	Error handling and validation
•	Unit testing (bonus points)

## If I had more time
- Improve tests (at the moment only really test the "happy path")
- Strengthen layers: split Application/Domain/Infrastructure projects
- Validation: add FluentValidation with a pipeline behavior so commands auto-validate
- Mediator: replace direct handler injection with MediatR (IRequest/IRequestHandler)

Thanks for considering my solution.
