
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Session_Task.Configuration
{
    internal class CourseCongig : IEntityTypeConfiguration<CourseCongig>
    {


        public void Configure(EntityTypeBuilder<CourseCongig> builder)
        {
            builder.HasKey(x => x.Id);
                   .
        }

        
    }
}
