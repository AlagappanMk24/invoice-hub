/** @type {import('tailwindcss').Config} */
module.exports = {
  content: [
    "./src/**/*.{html,ts,scss}",
    "./src/app/**/*.{html,ts,scss}",
    "./src/app/components/**/*.{html,ts,scss}"
  ],
  darkMode: 'class',
  theme: {
    extend: {},
  },
  plugins: [],
}