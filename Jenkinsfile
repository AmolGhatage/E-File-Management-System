pipeline {
    agent any

    stages {

        stage('Checkout') {
            steps {
                git branch: 'main',
                    url: 'https://github.com/AmolGhatage/E-File-Management-System.git'
            }
        }

        stage('Backend Restore') {
            steps {
                bat 'dotnet restore EFileFinancialAuditSystem.sln'
            }
        }

        stage('Backend Build') {
            steps {
                bat 'dotnet build EFileFinancialAuditSystem.sln --configuration Release --no-restore'
            }
        }

        stage('Frontend Install') {
            steps {
                dir('EFile-Frontend') {
                    bat 'npm install'
                }
            }
        }

        stage('Frontend Build') {
            steps {
                dir('EFile-Frontend') {
                    bat 'npm run build'
                }
            }
        }
    }

    post {
        success {
            echo 'E-File Financial Audit System Build Successful!'
        }

        failure {
            echo 'E-File Financial Audit System Build Failed!'
        }
    }
}