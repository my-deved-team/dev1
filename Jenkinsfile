pipeline {
    agent any
    triggers { githubPush() }
    environment { DOTNET_ROLL_FORWARD = 'Major' }
    stages {
        stage('Build') {
            steps { bat 'dotnet build Calculator.sln' }
        }
        stage('Test') {
            steps { bat 'dotnet run --project Calculator.Tests' }
        }
    }
}
