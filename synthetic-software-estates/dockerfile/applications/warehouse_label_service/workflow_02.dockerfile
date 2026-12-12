FROM eclipse-temurin:21-jre
WORKDIR /srv/app
COPY build/libs/service.jar /srv/app/service.jar
USER 10001:10001
EXPOSE 8080
ENTRYPOINT ["java", "-XX:MaxRAMPercentage=75", "-jar", "/srv/app/service.jar"]
