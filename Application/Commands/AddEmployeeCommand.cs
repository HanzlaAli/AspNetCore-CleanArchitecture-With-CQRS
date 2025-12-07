using Domain.Entities;
using Domain.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Commands
{
    public record AddEmployeeCommand(EmployeeEntity Employee): IRequest<EmployeeEntity>;

    public class AddEmployeeCommandHandler(IEmployeeRepoitory employeeRepoitory)
        : IRequestHandler<AddEmployeeCommand, EmployeeEntity>
    {
        public async Task<EmployeeEntity> Handle(AddEmployeeCommand request, CancellationToken cancellationToken)
        {
           return await employeeRepoitory.AddEmployeeAsync(request.Employee);
        }
    }
}
