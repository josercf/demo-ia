# Build stage
FROM node:20-alpine AS build
WORKDIR /app

# Copy package files
COPY payroll-tax-calculator/package*.json ./

# Install dependencies
RUN npm ci

# Copy application files
COPY payroll-tax-calculator/ .

# Build the application
RUN npm run build

# Production stage
FROM nginx:alpine
COPY --from=build /app/dist/payroll-tax-calculator/browser /usr/share/nginx/html

# Copy nginx configuration
COPY nginx.conf /etc/nginx/conf.d/default.conf

EXPOSE 80
CMD ["nginx", "-g", "daemon off;"]