all pathes are relative from this point


1- Change MyProject.sln name to "your project name" 


2 - inside MyPrject.sln , replace all "MyProject" to "your prject name" 

3- inside Tests Folder 
{
    1 - changes 
    MyProject.postman_environment.json
    MyProject.postman_collection.json
    To 
    "your project name".postman_....

    2- change 
    MyProject.Domain.UnitTests
    MyProject.Application.UnitTests
    MyProject.Application.SubcutaneousTests
    To
    "your project name"....

    3 - inside MyProject.Application.SubcutaneousTests folder (or its new name)
    {

     change    MyProject.Application.SubcutaneousTests.csproj 
     To "your prject name".Application.SubcutaneousTests.csproj

    }

    4 - inside MyProject.Application.UnitTests folder (or its new name)
    {
        change    MyProject.Application.UnitTests.csproj
     To "your project name".Application.UnitTests.csproj
    }

    5 - inside MyProject.Domain.UnitTests (or its new name)
    {
        change MyProject.Domain.UnitTests.csproj
        to "your project name".Domain.UnitTests.csproj
    }


    4- inside Code folder{

        

        in prometheus.yml {
            chenge "MyProject" to "your project name"
        }

        in Dockerfile{
            change "MyProject" to "your project name"
        }

        in docker-entrypoint.sh{
            change "MyProject" to "your project name"
        }

        in docker-compose.yml{
            change "MyProject" to "your project name"
        }

        in .env{
            change "MyProject" to "your project name"
        }


        change MyProject.Api name to "your project name".Api

        in MyProject.Api (or its new name)
        {

            change "MyProject.Api.csproj" to "your project name".Api.csproj

         in appsettings.json{
             change "MyProject" to "your project name"
         }

         

         in DependencyInjection.cs{
             change "MyProject" to "your project name"
         }

         in GlobalUsing{
             change "MyProject" to "your project name"
         }

         in OpenApi/Transformers/VersionInfoTransformer.cs
         {
             change "MyProject" to "your project name"
         }
        }

        change MyProject.Domain name to "your project name".Domain


        in MyProject.Domain (or its new name)
        {
            change "MyProject.Domain.csproj" to "your project name".Domain.csproj

            in GlobalUsing{
             change "MyProject" to "your project name"
         }

        }

        change MyProject.Infrastructure name to "your project name".Infrastructure

        in MyProject.Infrastructure (or its new name)
        {
            
            change "MyProject.Infrastructure.csproj" to "your project name".Infrastructure.csproj

            in GlobalUsing{
             change "MyProject" to "your project name"
         }



        }

        change MyProject.Application name to "your project name".Application


    in MyProject.Application (or its new name)
        {
            
            change "MyProject.Application.csproj" to "your project name".Application.csproj

            in GlobalUsing{
             change "MyProject" to "your project name"
         }

        



    }



}