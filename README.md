# EksamenSemester4
Opstartsguide:

Sørg for at have en container med RabbitMQ til at køre på port 15672, med default user Microservice og kodeord Eksamen4Kodeord:

docker run -d --name rabbitmq -p 5672:5672 -p 15672:15672 -e RABBITMQ_DEFAULT_USER=Microservice -e RABBITMQ_DEFAULT_PASS=Eksamen4Kodeord rabbitmq:management

Sørg derudover for at have Dapr cli installeret og kørende, og portene 3501, 3502, 3503, 3504, 3505, 3506 fri.
Sørg derudover for at have redis kørende på port 6379 til statestore. (Der er lavet meget begrænset funktionalitet til at hente ens kurv, som dog ikke bruges i OrderProcessingWorkflow.

Migrations burde køre automatisk ved opstart, så længe de autogenerede migrations mapper ikke slettes i projekterne. Der burde derudover blive seedet i databasen, så se denne for brugbare ID'er.

Ordreworkflowet vil afvise ordrer på over 1000 i pris, for at simulere manglende penge. Ved ordrer under 1000 vil disse godkendes.
Der er pt mange endpoints, som ikke er sikrede med authentication, authorization og inputvalidering. De mest gennemarbejdede ligger i UserService og ProductCatalogService. 

Jeg er opmærksom på, at der ikke stilles særligt høje krav til at have et gyldigt password, samt at secrets ligger tilgængelige. Dette er for at gøre test og opsætning lettere.

Rate limiting er kun slået til i API Gateway projektet, og kan tilgås via scalar dokument. Man kan ikke tilgå alle endpoints direkte fra Gateway, selvom de optræder i scalar dokumenterne der. 
Ligeledes kan hvert projekt åbnes, hvor scalar kan tilgås med alle dens nuværende api endpoints uden rate limiting.
