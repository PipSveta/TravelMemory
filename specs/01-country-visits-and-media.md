# Feature Specification: Country Visits and Media Archive

## Goal
Build a family and friends travel archive in *ASP.NET Framework 4.8 MVC 5* where *Country* is the primary anchor and *City* is optional.

## Core Hierarchy
- *Country* (required)
- *City* (optional; may be blank or Unknown)
- *Visit Dates* (one or more dates per country/city visit)
- *Media* (photos and videos attached to a visit)

## Authentication
- User registration and login screens (English UI, light/white theme).

## Media Fields
- owner — whose photos/videos these are
- uploaded_by — who uploaded the file to the system
- taken_by — who took the photo/video
- taken_at — date/time when the photo/video was captured
- story — optional short story or note

## AI Capabilities (Planned)
- Draft English captions/stories from uploaded media or notes.
- Search trips by country, city, date range, people, or story text.
- Summarize multiple visits to the same country or city.
-