
pipeline {

    agent any

    stages {

        stage('Checkout') {
            steps {
                checkout scm
            }
        }

        stage('NuGet Restore') {
            steps {
                bat 'dotnet restore SchoolERPAIChatbot.API.slnx'
            }
        }

        stage('Build') {
            steps {
                bat 'dotnet build SchoolERPAIChatbot.API.slnx --configuration Release --no-restore'
            }
        }

        stage('Unit Tests') {
            steps {
                bat 'dotnet test SchoolERPAIChatbot.API.slnx --configuration Release --no-build --no-restore'
            }
        }

        stage('Publish') {
            steps {
                bat 'dotnet publish SchoolERPAIChatbot.API/SchoolERPAIChatbot.API.csproj --configuration Release --no-build --no-restore --output publish'
            }
        }

    }

    post {

        success {
            archiveArtifacts artifacts: 'publish/**',
                             fingerprint: true

            echo 'CI Pipeline completed successfully!'
        }

        failure {
            echo 'CI Pipeline failed. Check console output.'
        }

        always {
            echo 'Pipeline execution completed.'
        }
    }
}
