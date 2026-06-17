import * as cdk from 'aws-cdk-lib';
import * as lambda from 'aws-cdk-lib/aws-lambda';
import * as apigateway from 'aws-cdk-lib/aws-apigateway';
import * as ec2 from 'aws-cdk-lib/aws-ec2';
import { Construct } from 'constructs';

export class TerminalApiStack extends cdk.Stack {
  constructor(scope: Construct, id: string, props?: cdk.StackProps) {
    super(scope, id, props);

    // =========================================================================
    // Import existing VPC
    // =========================================================================
    const vpc = ec2.Vpc.fromLookup(this, 'AWSLabsSmartParkingVpc', {
      vpcId: 'vpc-0d4552f466eec0924',
    });

    // =========================================================================
    // Security Group for Lambda
    // =========================================================================
    const lambdaSg = new ec2.SecurityGroup(this, 'AWSLabsSmartParkingLambdaSG', {
      vpc,
      description: 'Security group for AWSLabsSmartParking Terminal API Lambda',
      allowAllOutbound: true,
    });

    // =========================================================================
    // Lambda Function (Single .NET 8 Minimal API)
    // Connects to existing RDS in the same VPC
    // =========================================================================
    const terminalApiFunction = new lambda.Function(this, 'AWSLabsSmartParkingTerminalApiFn', {
      functionName: 'AWSLabsSmartParking-TerminalApi',
      runtime: lambda.Runtime.DOTNET_8,
      handler: 'SmartParking.TerminalApi',
      code: lambda.Code.fromAsset('../src/SmartParking.TerminalApi/bin/Release/net8.0/publish'),
      memorySize: 256,
      timeout: cdk.Duration.seconds(30),
      environment: {
        DB_CONNECTION_STRING: 'Server=loyalty-mssql.c9084c2cweml.ap-southeast-1.rds.amazonaws.com,1433;Database=SmartParking;User Id=admin;Password=nttloyalty2025;TrustServerCertificate=true;Encrypt=true;',
        ENVIRONMENT: 'prod',
      },
      vpc,
      securityGroups: [lambdaSg],
      description: 'AWSLabsSmartParking Terminal API - All endpoints',
    });

    // =========================================================================
    // API Gateway with API Key Authentication
    // =========================================================================
    const api = new apigateway.RestApi(this, 'AWSLabsSmartParkingTerminalApi', {
      restApiName: 'AWSLabsSmartParking-TerminalApi',
      description: 'AWSLabsSmartParking Terminal API for parking entry/exit operations',
      deployOptions: {
        stageName: 'prod',
        throttlingRateLimit: 100,
        throttlingBurstLimit: 200,
      },
      defaultCorsPreflightOptions: {
        allowOrigins: apigateway.Cors.ALL_ORIGINS,
        allowMethods: apigateway.Cors.ALL_METHODS,
      },
    });

    // API Key
    const apiKey = api.addApiKey('AWSLabsSmartParkingApiKey', {
      apiKeyName: 'AWSLabsSmartParking-TerminalApi-Key',
      description: 'API Key for AWSLabsSmartParking Terminal App access',
    });

    // Usage Plan
    const usagePlan = api.addUsagePlan('AWSLabsSmartParkingUsagePlan', {
      name: 'AWSLabsSmartParking-Terminal-Standard',
      description: 'Standard usage plan for AWSLabsSmartParking terminal devices',
      throttle: {
        rateLimit: 50,
        burstLimit: 100,
      },
      quota: {
        limit: 10000,
        period: apigateway.Period.DAY,
      },
    });

    usagePlan.addApiKey(apiKey);
    usagePlan.addApiStage({ stage: api.deploymentStage });

    // Lambda Integration
    const lambdaIntegration = new apigateway.LambdaIntegration(terminalApiFunction, {
      proxy: true,
    });

    // API Resources
    const parking = api.root.addResource('api').addResource('parking');

    parking.addResource('entry').addMethod('POST', lambdaIntegration, {
      apiKeyRequired: true,
    });

    parking.addResource('exit').addMethod('POST', lambdaIntegration, {
      apiKeyRequired: true,
    });

    const session = parking.addResource('session');
    session.addResource('{sessionId}').addMethod('GET', lambdaIntegration, {
      apiKeyRequired: true,
    });

    parking.addResource('validate-card').addMethod('POST', lambdaIntegration, {
      apiKeyRequired: true,
    });

    parking.addResource('balance').addMethod('POST', lambdaIntegration, {
      apiKeyRequired: true,
    });

    parking.addResource('load').addMethod('POST', lambdaIntegration, {
      apiKeyRequired: true,
    });

    parking.addResource('transactions').addMethod('POST', lambdaIntegration, {
      apiKeyRequired: true,
    });

    // =========================================================================
    // Outputs
    // =========================================================================
    new cdk.CfnOutput(this, 'ApiEndpoint', {
      value: api.url,
      description: 'AWSLabsSmartParking Terminal API Gateway endpoint URL',
    });

    new cdk.CfnOutput(this, 'ApiKeyId', {
      value: apiKey.keyId,
      description: 'API Key ID (retrieve value from API Gateway console)',
    });

    new cdk.CfnOutput(this, 'LambdaFunctionName', {
      value: terminalApiFunction.functionName,
      description: 'AWSLabsSmartParking Terminal API Lambda function name',
    });
  }
}
